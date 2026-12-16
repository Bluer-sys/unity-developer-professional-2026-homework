using Unity.Burst;
using Unity.Entities;

namespace Game
{
	[BurstCompile, UpdateAfter(typeof(MoneyIncomeSystem))]
	public partial struct PurchaseUnitSystem : ISystem
	{
		public void OnCreate(ref SystemState state)
		{
			state.RequireForUpdate<GameRunningTag>();
			state.RequireForUpdate<UnitCatalogItem>();
		}

		[BurstCompile]
		public void OnUpdate(ref SystemState state)
		{
			DynamicBuffer<UnitCatalogItem> catalog = SystemAPI.GetSingletonBuffer<UnitCatalogItem>(true);

			foreach ((
						 DynamicBuffer<PurchaseUnitRequest> requests,
						 DynamicBuffer<SpawnUnitRequest> spawnRequests,
						 RefRW<Money> money,
						 RefRO<PlayerBase> playerBase,
						 RefRO<EnemyBaseTarget> enemyBase,
						 RefRO<Team> team
					 ) in SystemAPI.Query<
						 DynamicBuffer<PurchaseUnitRequest>,
						 DynamicBuffer<SpawnUnitRequest>,
						 RefRW<Money>,
						 RefRO<PlayerBase>,
						 RefRO<EnemyBaseTarget>,
						 RefRO<Team>>()
					 .WithAll<Player, UnitSpawnArea>())
			{
				if (requests.IsEmpty)
					continue;

				for (var i = 0; i < requests.Length; i++)
				{
					if (!catalog.TryGetItem(requests[i].unitType, out UnitCatalogItem item) ||
						!UnitUseCase.CanPurchase(state.EntityManager, team.ValueRO.value,
							playerBase.ValueRO.value, enemyBase.ValueRO.value, money.ValueRO.value, item.price))
						continue;

					money.ValueRW.value -= item.price;
					spawnRequests.Add(new SpawnUnitRequest { prefab = item.prefab });
				}

				requests.Clear();
			}
		}
	}
}
