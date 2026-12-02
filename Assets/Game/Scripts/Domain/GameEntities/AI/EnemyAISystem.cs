using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;

namespace Game
{
	[BurstCompile, UpdateAfter(typeof(SpawnUnitSystem))]
	public partial struct EnemyAISystem : ISystem
	{
		private const uint RandomSeed = 96271;

		private Random _random;

		public void OnCreate(ref SystemState state)
		{
			state.RequireForUpdate<GameState>();
			state.RequireForUpdate<EnemyAI>();
			state.RequireForUpdate<UnitCatalogItem>();
			_random = new Random(RandomSeed);
		}

		[BurstCompile]
		public void OnUpdate(ref SystemState state)
		{
			bool isRunning = SystemAPI.GetSingleton<GameState>().IsRunning;
			if (!isRunning)
				return;

			DynamicBuffer<UnitCatalogItem> catalog = SystemAPI.GetSingletonBuffer<UnitCatalogItem>(true);

			foreach ((
						 RefRW<EnemyAI> enemyAI,
						 RefRO<Money> money,
						 DynamicBuffer<PurchaseUnitRequest> requests,
						 DynamicBuffer<PurchaseUnitEvent> events,
						 RefRO<PlayerBase> playerBase,
						 RefRO<EnemyBaseTarget> enemyBase,
						 RefRO<Team> team
					 ) in SystemAPI.Query<
						 RefRW<EnemyAI>,
						 RefRO<Money>,
						 DynamicBuffer<PurchaseUnitRequest>,
						 DynamicBuffer<PurchaseUnitEvent>,
						 RefRO<PlayerBase>,
						 RefRO<EnemyBaseTarget>,
						 RefRO<Team>>()
					 .WithAll<Player, UnitSpawnArea, SpawnUnitRequest>())
			{
				if (enemyAI.ValueRO.isWaitingForPurchase)
				{
					if (events.Length > 0)
						enemyAI.ValueRW.selectedUnit = UnitType.None;
					else if (requests.Length > 0)
						continue;

					enemyAI.ValueRW.isWaitingForPurchase = false;
				}

				if (catalog.IsEmpty || requests.Length > 0)
					continue;

				if (!catalog.TryGetItem(enemyAI.ValueRO.selectedUnit, out UnitCatalogItem item))
				{
					item = catalog[_random.NextInt(catalog.Length)];
					enemyAI.ValueRW.selectedUnit = item.unitType;
				}

				bool canSpawn = UnitUseCase.CanSpawn(state.EntityManager, isRunning,
					team.ValueRO.value, playerBase.ValueRO.value, enemyBase.ValueRO.value);
				if (!UnitUseCase.CanPurchase(canSpawn, money.ValueRO.value, item.price))
					continue;

				requests.Add(new PurchaseUnitRequest { unitType = item.unitType });
				enemyAI.ValueRW.isWaitingForPurchase = true;
			}
		}
	}
}
