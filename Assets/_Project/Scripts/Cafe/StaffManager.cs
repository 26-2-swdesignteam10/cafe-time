using System.Collections.Generic;
using System.Linq;
using CafeTime.Core;
using UnityEngine;

namespace CafeTime.Cafe
{
    // 오늘 고용한 알바생을 맵에 내보내고 일감을 나눈다 (ADR-0057). 같은 테이블·퇴식구·싱크대를 두 명이 맡지 않게 맡은 일을 표시해 둔다.
    // 동선은 손님처럼 길찾기 없이 정해 둔 통로를 따른다: 주방 가로 통로 → 주방 출입구 → 포스기 줄 왼쪽 끝(hub) → 홀
    public class StaffManager : MonoBehaviour
    {
        // 맵 위 장소와 그곳에서 hub 까지 가는 꺾은 점들
        public class Place
        {
            public Vector3 Point;
            public List<Vector3> ToHub;
            public Vector2 Facing = Vector2.down; // 도착해서 바라볼 방향
        }

        public static StaffManager Instance { get; private set; }

        [SerializeField] StaffLook[] looks;
        [SerializeField] CafeTable[] tables;
        [Tooltip("음료를 맡은 알바생이 완성 음료를 올리고, 서빙 알바생이 쟁반을 드는 픽업대 (ADR-0074, ADR-0077)")]
        [SerializeField] PickupScreen pickup;
        [Tooltip("음료를 맡은 알바생이 만드는 음료와 진행 게이지 (화면 왼쪽 위 상태 바 아래)")]
        [SerializeField] StaffDrinkHud drinkHud;
        [SerializeField] Sprite gaugeFrame;
        [SerializeField] Sprite gaugeFill;

        [Header("동선 (맵 좌표, CustomerManager 동선과 같은 통로)")]
        [SerializeField] Vector2 hub = new Vector2(2.5f, 7.25f);  // 주방 출입구 바로 아래, 포스기 줄 왼쪽 끝
        [SerializeField] float kitchenDoorX = 2f;                  // 주방 출입구 (x1~2 칸)
        [SerializeField] float kitchenLaneY = 10.2f;               // 주방 안 가로 통로
        [SerializeField] Vector2 dishSpot = new Vector2(1.75f, 11f);
        [SerializeField] Vector2 drinkSpot = new Vector2(6.375f, 11f); // 음료 제조실 앞
        [SerializeField] Vector2 trayReturnSpot = new Vector2(2.5f, 4.2f);
        [SerializeField] Vector2 idleSpot = new Vector2(3.4f, 10.2f);
        [SerializeField] float idleSpacing = 1.3f;
        [SerializeField] float hallRouteX = 9.5f;
        [SerializeField] float hallLaneY = 3.7f;
        [SerializeField] float hallAisleX = 11.1f;
        [Tooltip("테이블 청소만 맡은 알바생이 서 있는 홀 자리 (좌석 구역 세로 통로, ADR-0077)")]
        [SerializeField] Vector2 hallPost = new Vector2(11.1f, 3.7f);
        [Tooltip("서빙 알바생이 쟁반을 드는 픽업대 앞 (ADR-0077)")]
        [SerializeField] Vector2 pickupSpot = new Vector2(7.625f, 7.25f);
        [Tooltip("서빙 알바생이 쉬는 자리 (픽업대 오른쪽 끝 통로, ADR-0077). 홀로 꺾는 갈림점과 같은 곳이라 오가며 되돌아 걷지 않는다")]
        [SerializeField] Vector2 serveIdleSpot = new Vector2(9.5f, 7.25f);

        readonly HashSet<CafeTable> claimedTables = new HashSet<CafeTable>();
        bool traysClaimed;
        bool dishesClaimed;
        readonly Dictionary<Order, StaffDefinition> drinkClaims = new Dictionary<Order, StaffDefinition>();
        // 알바생이 지금 만들고 있는 음료 줄과 몇 번째 잔인지 (1부터). 주문 내역·픽업대에 표시
        readonly Dictionary<Order, (OrderLine line, int cup)> drinkMaking = new Dictionary<Order, (OrderLine, int)>();

        void Awake() => Instance = this;

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void Start()
        {
            var save = SaveSystem.Current;
            var balance = GameBalance.Instance;
            if (save == null) return;
            for (int i = 0; i < save.hiredStaff.Count; i++)
            {
                var definition = balance.FindStaff(save.hiredStaff[i]);
                var look = looks.FirstOrDefault(l => l.id == save.hiredStaff[i]);
                if (definition == null || look == null) continue;
                var idle = IdlePlace(definition, i);
                var body = Customer.Create(transform, look.look, idle.Point);
                body.name = $"Staff {definition.Id}";
                body.Face(Vector2.down);
                body.gameObject.AddComponent<StaffWorker>().Init(definition, body, this, idle);
            }
        }

        // ───────── 장소 ─────────

        Place Kitchen(Vector2 point, Vector2 facing) => new Place
        {
            Point = point,
            Facing = facing,
            ToHub = new List<Vector3>
            {
                new Vector3(point.x, kitchenLaneY), new Vector3(kitchenDoorX, kitchenLaneY),
                new Vector3(kitchenDoorX, hub.y), hub,
            },
        };

        // 쉬는 자리 (ADR-0077): 서빙 알바생은 픽업대 옆, 테이블 청소만 맡은 알바생은 홀, 나머지는 주방
        Place IdlePlace(StaffDefinition staff, int index)
        {
            if (staff.Does(StaffTask.Serve)) return PickupSide(serveIdleSpot, Vector2.up);
            if (staff.Tasks == StaffTask.Tables) return HallPost;
            return Kitchen(idleSpot + Vector2.right * idleSpacing * index, Vector2.down);
        }

        // 픽업대 앞 줄(hub 와 같은 높이)의 자리. 홀로 갈 때는 진열대 오른쪽 통로로 바로 꺾는다
        Place PickupSide(Vector2 point, Vector2 facing) => new Place
        {
            Point = point,
            Facing = facing,
            ToHub = new List<Vector3> { new Vector3(hallRouteX, hub.y), hub },
        };

        public Place PickupPlace => PickupSide(pickupSpot, Vector2.up);

        Place HallPost => new Place
        {
            Point = hallPost,
            Facing = Vector2.down,
            ToHub = new List<Vector3>
            {
                new Vector3(hallAisleX, hallLaneY), new Vector3(hallRouteX, hallLaneY), new Vector3(hallRouteX, hub.y), hub,
            },
        };

        public Place DishPlace => Kitchen(dishSpot, Vector2.up);

        // DAY별 주방 배치에 맞춘 설거지·음료 자리 (KitchenLayout, ADR-0079)
        public void SetKitchenSpots(Vector2 dish, Vector2 drink)
        {
            dishSpot = dish;
            drinkSpot = drink;
        }

        public Place DrinkPlace => Kitchen(drinkSpot, Vector2.up);

        public PickupScreen Pickup => pickup;
        public StaffDrinkHud DrinkHud => drinkHud;
        public Sprite GaugeFrame => gaugeFrame;
        public Sprite GaugeFill => gaugeFill;

        public Place TrayReturnPlace => new Place { Point = trayReturnSpot, Facing = Vector2.left, ToHub = new List<Vector3> { hub } };

        // 테이블 뒤 가로 통로에서 닦는다
        public Place TablePlace(CafeTable table) => new Place
        {
            Point = new Vector3(table.transform.position.x, table.LaneY),
            Facing = Vector2.down,
            ToHub = new List<Vector3>
            {
                new Vector3(hallAisleX, table.LaneY), new Vector3(hallAisleX, hallLaneY),
                new Vector3(hallRouteX, hallLaneY), new Vector3(hallRouteX, hub.y), hub,
            },
        };

        // from → to 경로. 두 장소가 hub 까지 함께 지나는 뒷부분은 건너뛰고, 처음 만나는 갈림점에서 꺾는다
        public static List<Vector3> Route(Place from, Place to)
        {
            var a = new List<Vector3>(from.ToHub);
            var b = new List<Vector3>(to.ToHub);
            Vector3? junction = null;
            while (a.Count > 0 && b.Count > 0 && (a[a.Count - 1] - b[b.Count - 1]).sqrMagnitude < 0.0001f)
            {
                junction = a[a.Count - 1];
                a.RemoveAt(a.Count - 1);
                b.RemoveAt(b.Count - 1);
            }
            var path = a;
            if (junction != null) path.Add(junction.Value);
            b.Reverse();
            path.AddRange(b);
            path.Add(to.Point);
            return path;
        }

        // ───────── 일감 맡기 ─────────

        // 청소 요청이 있고 아직 아무도 맡지 않은 테이블
        public bool TryClaimTable(out CafeTable table)
        {
            table = tables.FirstOrDefault(t => t.CleaningRequested && !claimedTables.Contains(t));
            if (table == null) return false;
            claimedTables.Add(table);
            return true;
        }

        public bool HasTableWork => tables.Any(t => t.CleaningRequested && !claimedTables.Contains(t));

        public void ReleaseTable(CafeTable table) => claimedTables.Remove(table);

        public bool TryClaimTrays()
        {
            if (traysClaimed || TrayReturn.Instance == null || TrayReturn.Instance.Slots.All(s => s == null)) return false;
            return traysClaimed = true;
        }

        public void ReleaseTrays() => traysClaimed = false;

        public bool TryClaimDishes()
        {
            if (dishesClaimed || DishStation.Instance == null || DishStation.Instance.InSink == null) return false;
            return dishesClaimed = true;
        }

        public void ReleaseDishes() => dishesClaimed = false;

        // 음료 제작 (ADR-0074): 일반 손님 주문 중 픽업대에 아무것도 안 올라갔고 아무도 맡지 않은 가장 오래된 주문.
        // 단체·인플루언서·진상 손님 다시 만들기·보스 주문은 플레이어가 직접 한다
        public bool TryClaimDrinkOrder(StaffDefinition staff, out Order order)
        {
            order = null;
            if (pickup == null || OrderBoard.Instance == null) return false;
            order = OrderBoard.Instance.Orders.FirstOrDefault(o => !o.IsEvent && !o.IsRemake && !o.IsBoss && o.ItemCount > 0
                && !drinkClaims.ContainsKey(o) && pickup.PlacedCount(o) == 0 && !pickup.IsOut(o));
            if (order == null) return false;
            drinkClaims[order] = staff;
            OrderBoard.Instance.NotifyChanged(); // 주문 내역·픽업대에 '제조 중' 표시
            return true;
        }

        // 서빙 (ADR-0077): 다 채운 쟁반이 있고 그 손님이 앉아 기다리는지. 쟁반은 픽업대에 도착해서 든다
        public bool HasServeWork => pickup != null && OrderBoard.Instance != null && OrderBoard.Instance.Orders.Any(o =>
            !o.IsEvent && !pickup.IsOut(o) && o.ItemCount > 0 && pickup.PlacedCount(o) >= o.ItemCount
            && o.Party != null && o.Party.Current == CustomerParty.State.Waiting);

        public void ReleaseDrinkOrder(Order order)
        {
            drinkMaking.Remove(order);
            if (!drinkClaims.Remove(order)) return;
            if (OrderBoard.Instance != null) OrderBoard.Instance.NotifyChanged();
        }

        // 알바생이 이 주문의 cup 번째 잔(line 메뉴)을 만들기 시작했다
        public void SetDrinkMaking(Order order, OrderLine line, int cup)
        {
            if (!drinkClaims.ContainsKey(order)) return;
            drinkMaking[order] = (line, cup);
            if (OrderBoard.Instance != null) OrderBoard.Instance.NotifyChanged();
        }

        // 알바생이 지금 만들고 있는 음료 줄. 없으면 null
        public OrderLine DrinkMakingLine(Order order) =>
            order != null && drinkMaking.TryGetValue(order, out var making) ? making.line : null;

        // "베테랑 영자 씨 제조 중 (1/2)". 알바생이 맡지 않았으면 null
        public string DrinkMakerStatus(Order order)
        {
            string maker = DrinkMakerName(order);
            if (maker == null) return null;
            return drinkMaking.TryGetValue(order, out var making) ? $"{maker} 제조 중 ({making.cup}/{order.ItemCount})" : $"{maker} 제조 중";
        }

        // 이 주문을 만들고 있는 알바생 이름. 없으면 null
        public string DrinkMakerName(Order order) =>
            order != null && drinkClaims.TryGetValue(order, out var staff) ? staff.DisplayName : null;
    }
}
