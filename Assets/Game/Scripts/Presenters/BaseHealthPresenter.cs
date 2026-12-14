using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Game
{
	public sealed class BaseHealthPresenter : MonoBehaviour
	{
		[SerializeField] private HealthView[] _views;

		private readonly Dictionary<TeamType, (int health, int maxHealth)> _healthByTeam = new();
		private World _world;
		private EntityQuery? _basesQuery;

		private void OnDisable()
		{
			ReleaseQuery();
		}

		private void LateUpdate()
		{
			World world = World.DefaultGameObjectInjectionWorld;
			if (world != null && !world.IsCreated)
				world = null;

			if (_world != world)
			{
				ReleaseQuery();
				_healthByTeam.Clear();
				_world = world;
			}

			foreach (HealthView view in _views)
			{
				_healthByTeam.TryGetValue(view.Team, out var previous);
				_healthByTeam[view.Team] = (0, previous.maxHealth);
			}

			if (world != null)
				ReadBaseHealth(world.EntityManager);

			foreach (HealthView view in _views)
			{
				var (health, maxHealth) = _healthByTeam[view.Team];
				view.SetHealth(health, maxHealth);
			}
		}

		private void ReadBaseHealth(EntityManager entityManager)
		{
			_basesQuery ??= entityManager.CreateEntityQuery(
				ComponentType.ReadOnly<Base>(),
				ComponentType.ReadOnly<Team>(),
				ComponentType.ReadOnly<Health>(),
				ComponentType.ReadOnly<MaxHealth>());

			using NativeArray<Entity> bases = _basesQuery.Value.ToEntityArray(Allocator.Temp);
			foreach (Entity entity in bases)
			{
				TeamType team = entityManager.GetComponentData<Team>(entity).value;
				int maxHealth = Mathf.Max(entityManager.GetComponentData<MaxHealth>(entity).value, 0);
				int health = Mathf.Clamp(entityManager.GetComponentData<Health>(entity).value, 0, maxHealth);
				_healthByTeam[team] = (health, maxHealth);
			}
		}

		private void ReleaseQuery()
		{
			if (_world != null && _world.IsCreated)
				_basesQuery?.Dispose();

			_basesQuery = null;
		}
	}
}
