using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CafeTime.Title
{
    // 시작 화면 배경 애니메이션 (SFR-001, 2026-12-03 사용자 요청): 정지된 카페 실내 그림 위에 효과를 겹친다.
    // 커피 김이 피어오르고, 햇살 속 먼지가 반짝이며 떠다니고, 창가에서 꽃잎이 날리고, 천장 덩굴이 살랑이고, 조명이 은은하게 깜빡인다.
    // 위치는 배경 그림 기준 0~1 좌표(왼쪽 위 원점). area 는 배경 그림이 실제로 보이는 영역(같은 비율)이다
    public class TitleBackgroundFx : MonoBehaviour
    {
        [SerializeField] RectTransform area;

        [Header("커피 김")]
        [SerializeField] Sprite steam;
        [SerializeField] Vector2[] steamSources;
        [SerializeField] int wispsPerSource = 3;
        [SerializeField] float steamLife = 3.2f;
        [SerializeField] float steamRise = 80f;        // px (1920 기준 화면)
        [SerializeField] Vector2 steamSize = new Vector2(30, 60);

        [Header("햇살 먼지")]
        [SerializeField] Sprite dust;
        [SerializeField] Rect sunbeam;
        [SerializeField] int dustCount = 30;
        [SerializeField] Vector2 dustSize = new Vector2(4, 9);
        [SerializeField] float dustDrift = 8f;         // px/초

        [Header("꽃잎")]
        [SerializeField] Sprite petal;
        [SerializeField] Rect petalSpawn;
        [SerializeField] int petalCount = 5;
        [SerializeField] float petalSize = 14f;
        [SerializeField] Vector2 petalSpeed = new Vector2(35f, -28f); // 오른쪽 아래로

        [Header("조명·덩굴")]
        [SerializeField] Image[] lampGlows;
        [SerializeField] float glowAlpha = 0.5f;
        [SerializeField] float glowFlicker = 0.18f;
        [SerializeField] RectTransform[] vines;        // pivot = 매달린 지점
        [SerializeField] float vineAngle = 1.5f;       // 도

        class Mote
        {
            public RectTransform Rect;
            public Image Image;
            public Vector2 Pos;
            public Vector2 Velocity;
            public float Phase;
            public float Speed;
            public float Age;
            public float Life;
        }

        readonly List<Mote> wisps = new List<Mote>();
        readonly List<Mote> motes = new List<Mote>();
        readonly List<Mote> petals = new List<Mote>();

        void Start()
        {
            for (int s = 0; s < steamSources.Length; s++)
                for (int i = 0; i < wispsPerSource; i++)
                    wisps.Add(new Mote { Rect = NewImage("Steam", steam, steamSize, out var img), Image = img,
                        Pos = steamSources[s], Phase = (float)i / wispsPerSource, Speed = Random.value * 10f });
            for (int i = 0; i < dustCount; i++)
            {
                float size = Random.Range(dustSize.x, dustSize.y);
                motes.Add(new Mote { Rect = NewImage("Dust", dust, Vector2.one * size, out var img), Image = img,
                    Pos = RandomIn(sunbeam), Velocity = Random.insideUnitCircle * dustDrift,
                    Phase = Random.value * 10f, Speed = Random.Range(0.6f, 1.6f) });
            }
            for (int i = 0; i < petalCount; i++)
            {
                var p = new Mote { Rect = NewImage("Petal", petal, Vector2.one * petalSize, out var img), Image = img };
                Respawn(p);
                p.Age = Random.value * p.Life; // 처음부터 화면 여기저기에
                petals.Add(p);
            }
        }

        void Update()
        {
            float t = Time.time, dt = Time.deltaTime;
            Vector2 size = area.rect.size;

            foreach (var w in wisps)
            {
                float k = Mathf.Repeat(t / steamLife + w.Phase, 1f);
                w.Rect.anchoredPosition = ToLocal(w.Pos) + new Vector2(Mathf.Sin(k * Mathf.PI * 2f + w.Speed) * 6f, steamSize.y * 0.5f + k * steamRise); // 잔 입구 위에서 시작
                w.Rect.localScale = Vector3.one * (0.6f + 0.7f * k);
                SetAlpha(w.Image, Mathf.Sin(k * Mathf.PI) * 0.75f);
            }

            foreach (var m in motes)
            {
                m.Pos += new Vector2(m.Velocity.x / size.x, -m.Velocity.y / size.y) * dt;
                if (!sunbeam.Contains(m.Pos)) // 햇살 밖으로 나가면 반대편으로
                    m.Pos = new Vector2(Wrap(m.Pos.x, sunbeam.xMin, sunbeam.xMax), Wrap(m.Pos.y, sunbeam.yMin, sunbeam.yMax));
                m.Rect.anchoredPosition = ToLocal(m.Pos);
                SetAlpha(m.Image, 0.25f + 0.65f * (0.5f + 0.5f * Mathf.Sin(t * m.Speed * 2f + m.Phase)));
            }

            foreach (var p in petals)
            {
                p.Age += dt;
                if (p.Age >= p.Life) Respawn(p);
                p.Pos += new Vector2(p.Velocity.x / size.x, -p.Velocity.y / size.y) * dt;
                p.Rect.anchoredPosition = ToLocal(p.Pos) + Vector2.right * (Mathf.Sin(p.Age * 2f + p.Phase) * 10f);
                p.Rect.localEulerAngles = new Vector3(0, 0, p.Phase * 40f + p.Age * p.Speed);
                float k = p.Age / p.Life;
                SetAlpha(p.Image, Mathf.Clamp01(Mathf.Min(k, 1f - k) * 6f) * 0.9f);
            }

            for (int i = 0; i < lampGlows.Length; i++)
            {
                float noise = Mathf.PerlinNoise(t * 1.3f, i * 7.1f) - 0.5f;
                SetAlpha(lampGlows[i], glowAlpha + noise * 2f * glowFlicker);
            }

            for (int i = 0; i < vines.Length; i++) // 느린 사인 두 개를 섞어 바람에 흔들리듯
                vines[i].localEulerAngles = new Vector3(0, 0, vineAngle * (0.7f * Mathf.Sin(t * 0.9f + i * 1.7f) + 0.3f * Mathf.Sin(t * 2.3f + i)));
        }

        void Respawn(Mote p)
        {
            p.Pos = RandomIn(petalSpawn);
            p.Velocity = new Vector2(petalSpeed.x * Random.Range(0.7f, 1.3f), petalSpeed.y * Random.Range(0.7f, 1.3f));
            p.Phase = Random.value * 10f;
            p.Speed = Random.Range(-60f, 60f);
            p.Age = 0f;
            p.Life = Random.Range(7f, 11f);
        }

        RectTransform NewImage(string name, Sprite sprite, Vector2 size, out Image image)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)go.transform;
            rt.SetParent(area, false);
            rt.sizeDelta = size;
            image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            SetAlpha(image, 0f);
            return rt;
        }

        // 0~1 그림 좌표(왼쪽 위 원점) → area 가운데 기준 로컬 좌표
        Vector2 ToLocal(Vector2 uv) => new Vector2((uv.x - 0.5f) * area.rect.width, (0.5f - uv.y) * area.rect.height);

        static Vector2 RandomIn(Rect r) => new Vector2(Random.Range(r.xMin, r.xMax), Random.Range(r.yMin, r.yMax));

        static float Wrap(float v, float min, float max) => v < min ? max : v > max ? min : v;

        static void SetAlpha(Image image, float alpha)
        {
            var c = image.color;
            c.a = Mathf.Clamp01(alpha);
            image.color = c;
        }
    }
}
