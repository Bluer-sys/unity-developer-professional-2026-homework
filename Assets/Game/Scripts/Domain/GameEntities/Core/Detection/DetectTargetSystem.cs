using Unity.Burst;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

namespace Game
{
	[BurstCompile, UpdateAfter(typeof(UpdateSpatialHashSystem))]
	public partial struct DetectTargetSystem : ISystem
	{
		private ComponentLookup<LocalTransform> _transformLookup;
		private ComponentLookup<Team> _teamLookup;
		private ComponentLookup<Health> _healthLookup;
		private ComponentLookup<Base> _baseLookup;
		private ComponentLookup<EnemyBaseTarget> _enemyBaseLookup;

		public void OnCreate(ref SystemState state)
		{
			state.RequireForUpdate<GameRunningTag>();

			_transformLookup = state.GetComponentLookup<LocalTransform>(true);
			_teamLookup = state.GetComponentLookup<Team>(true);
			_healthLookup = state.GetComponentLookup<Health>(true);
			_baseLookup = state.GetComponentLookup<Base>(true);
			_enemyBaseLookup = state.GetComponentLookup<EnemyBaseTarget>(true);

			state.RequireForUpdate<SpatialHashData>();
		}

		[BurstCompile]
		public void OnUpdate(ref SystemState state)
		{
			_transformLookup.Update(ref state);
			_teamLookup.Update(ref state);
			_healthLookup.Update(ref state);
			_baseLookup.Update(ref state);
			_enemyBaseLookup.Update(ref state);

			state.Dependency = new DetectJob
			{
				DeltaTime = SystemAPI.Time.DeltaTime,
				SpatialHash = SystemAPI.GetSingleton<SpatialHashData>(),
				TransformLookup = _transformLookup,
				TeamLookup = _teamLookup,
				HealthLookup = _healthLookup,
				BaseLookup = _baseLookup,
				EnemyBaseLookup = _enemyBaseLookup
			}.ScheduleParallel(state.Dependency);
		}

		[BurstCompile, WithAll(typeof(Unit))]
		public partial struct DetectJob : IJobEntity
		{
			public float DeltaTime;

			[NativeDisableUnsafePtrRestriction]
			public SpatialHashData SpatialHash;

			[ReadOnly]
			public ComponentLookup<LocalTransform> TransformLookup;

			[ReadOnly]
			public ComponentLookup<Team> TeamLookup;

			[ReadOnly]
			public ComponentLookup<Health> HealthLookup;

			[ReadOnly]
			public ComponentLookup<Base> BaseLookup;

			[ReadOnly]
			public ComponentLookup<EnemyBaseTarget> EnemyBaseLookup;

			private void Execute(
					Entity entity,
					in LocalTransform transform,
					in UnitOwner owner,
					in Team team,
					in Health health,
					in DetectionRadius detectionRadius,
					ref DetectionCooldown cooldown,
					ref TargetEntity target
				)
			{
				if (health.IsDead())
				{
					target.value = Entity.Null;
					return;
				}

				var condition = new IsEnemyPredicate(entity,
					team.value,
					TeamLookup,
					HealthLookup);

				Entity enemyBase = EnemyBaseLookup.TryGetComponent(owner.value, out EnemyBaseTarget baseTarget)
					? baseTarget.value
					: Entity.Null;

				if (!DetectionUseCase.CanKeepTarget(target.value, enemyBase, transform.Position,
						detectionRadius, condition, TransformLookup, BaseLookup))
					target.value = Entity.Null;

				cooldown.time = math.max(cooldown.time - DeltaTime, 0f);

				if (cooldown.time <= 0f)
				{
					target.value = SpatialHash.FindClosest(transform.Position,
						detectionRadius.value,
						in condition,
						TransformLookup);
					cooldown.time = cooldown.duration;
				}

				if (target.value == Entity.Null)
					target.value = DetectionUseCase.GetEnemyBase(enemyBase, condition, TransformLookup);
			}
		}
	}
}
