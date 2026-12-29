using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Game
{
	public sealed class BaseHealthPresenter : MonoBehaviour
	{
		[SerializeField] private HealthView[] _views;

		private World _world;
		private EntityQuery _basesQuery;

		private void OnDisable()
		{
			Disconnect();
		}

		private void LateUpdate()
		{
			if (!TryConnect())
			{
				foreach (HealthView view in _views)
					view.SetHealth(0, 0);

				return;
			}

			EntityManager entityManager = _world.EntityManager;
			using NativeArray<Entity> bases = _basesQuery.ToEntityArray(Allocator.Temp);
			foreach (HealthView view in _views)
				UpdateView(view, bases, entityManager);
		}

		private void UpdateView(HealthView view, NativeArray<Entity> bases, EntityManager entityManager)
		{
			foreach (Entity entity in bases)
			{
				if (entityManager.GetComponentData<Team>(entity).value != view.Team)
					continue;

				int maxHealth = Mathf.Max(entityManager.GetComponentData<MaxHealth>(entity).value, 0);
				int health = Mathf.Clamp(entityManager.GetComponentData<Health>(entity).value, 0, maxHealth);
				view.SetHealth(health, maxHealth);
				return;
			}

			view.SetHealth(0, 0);
		}

		private bool TryConnect()
		{
			World world = World.DefaultGameObjectInjectionWorld;
			if (_world == world && world != null && world.IsCreated)
				return true;

			Disconnect();

			if (world == null || !world.IsCreated)
				return false;

			_world = world;
			_basesQuery = world.EntityManager.CreateEntityQuery(
				ComponentType.ReadOnly<Base>(),
				ComponentType.ReadOnly<Team>(),
				ComponentType.ReadOnly<Health>(),
				ComponentType.ReadOnly<MaxHealth>());

			return true;
		}

		private void Disconnect()
		{
			if (_world != null && _world.IsCreated)
				_basesQuery.Dispose();

			_world = null;
			_basesQuery = default;
		}
	}
}
