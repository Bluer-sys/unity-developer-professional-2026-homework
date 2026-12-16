using Unity.Entities;
using UnityEngine;

namespace Game
{
	public sealed class PlayerAuthoring : MonoBehaviour
	{
		[SerializeField]
		private TeamType _team;

		[SerializeField]
		private Transform _playerBase;

		[SerializeField]
		private Transform _enemyBase;

		[SerializeField]
		private int _initialMoney;

		[SerializeField]
		private float _incomePeriod = 1f;

		[SerializeField]
		private Vector3 _spawnOffset;

		[SerializeField]
		private float _spawnRadius = 2f;

		private sealed class Baker : Baker<PlayerAuthoring>
		{
			public override void Bake(PlayerAuthoring authoring)
			{
				Entity entity = GetEntity(TransformUsageFlags.None);

				AddComponent<Player>(entity);
				AddComponent(entity, new Team { value = authoring._team });
				AddComponent(entity, new PlayerBase { value = GetEntity(authoring._playerBase, TransformUsageFlags.Dynamic) });
				AddComponent(entity, new EnemyBaseTarget { value = GetEntity(authoring._enemyBase, TransformUsageFlags.Dynamic) });
				AddComponent(entity, new Money { value = authoring._initialMoney });
				AddComponent(entity, new MoneyIncome
				{
					time = 0f,
					duration = authoring._incomePeriod
				});
				AddComponent(entity, new UnitSpawnArea
				{
					offset = authoring._spawnOffset,
					radius = authoring._spawnRadius
				});
				AddBuffer<PurchaseUnitRequest>(entity);
				AddBuffer<SpawnUnitRequest>(entity);
				AddComponent<SpawnUnitEvent>(entity);
				SetComponentEnabled<SpawnUnitEvent>(entity, false);

				if (authoring._team == TeamType.Red)
					AddComponent<EnemyAI>(entity);
			}
		}
	}
}
