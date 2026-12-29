using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Game
{
	public sealed class CardsPresenter : MonoBehaviour
	{
		[SerializeField] private UnitCardView[] _views;

		private World _world;
		private EntityQuery _cardsQuery;

		private void OnEnable()
		{
			foreach (UnitCardView view in _views)
				view.enabled = true;
		}

		private void OnDisable()
		{
			Disconnect();

			foreach (UnitCardView view in _views)
			{
				if (view != null)
					view.enabled = false;
			}
		}

		private void LateUpdate()
		{
			World world = World.DefaultGameObjectInjectionWorld;
			bool worldChanged = world != _world;
			EntityManager entityManager = default;
			Entity player = Entity.Null;
			Entity gameState = Entity.Null;
			DynamicBuffer<UnitCatalogItem> catalog = default;
			bool hasRunningTag = false;
			TeamType team = default;
			Entity playerBase = Entity.Null;
			Entity enemyBase = Entity.Null;
			int money = 0;

			if (TryConnect(world))
			{
				entityManager = world.EntityManager;
				ReadEntities(entityManager, out player, out gameState, out catalog);

				if (player != Entity.Null && gameState != Entity.Null)
				{
					money = entityManager.GetComponentData<Money>(player).value;
					hasRunningTag = entityManager.HasComponent<GameRunningTag>(gameState);
					team = entityManager.GetComponentData<Team>(player).value;
					playerBase = entityManager.GetComponentData<PlayerBase>(player).value;
					enemyBase = entityManager.GetComponentData<EnemyBaseTarget>(player).value;
				}
			}

			foreach (UnitCardView view in _views)
			{
				bool clicked = view.ConsumeClick();

				if (!catalog.IsCreated || !catalog.TryGetItem(view.UnitType, out UnitCatalogItem item))
				{
					view.SetUnavailable(isVisible: gameState == Entity.Null);
					continue;
				}

				bool canPurchase = hasRunningTag && UnitUseCase.CanPurchase(entityManager, team,
					playerBase, enemyBase, money, item.price);

				if (clicked && !worldChanged && canPurchase)
					entityManager
						.GetBuffer<PurchaseUnitRequest>(player)
						.Add(new PurchaseUnitRequest { unitType = item.unitType });

				view.Refresh(money, item.price, canPurchase);
			}
		}

		private void ReadEntities(EntityManager entityManager, out Entity player, out Entity gameState,
			out DynamicBuffer<UnitCatalogItem> catalog)
		{
			player = Entity.Null;
			gameState = Entity.Null;
			catalog = default;

			Entity catalogEntity = Entity.Null;
			int gameStateCount = 0;
			int catalogCount = 0;

			using NativeArray<Entity> entities = _cardsQuery.ToEntityArray(Allocator.Temp);
			foreach (Entity entity in entities)
			{
				if (entityManager.HasComponent<Player>(entity))
					player = entity;

				if (entityManager.HasComponent<GameState>(entity))
				{
					gameState = entity;
					gameStateCount++;
				}

				if (entityManager.HasBuffer<UnitCatalogItem>(entity))
				{
					catalogEntity = entity;
					catalogCount++;
				}
			}

			if (gameStateCount != 1)
				gameState = Entity.Null;

			if (gameState != Entity.Null && catalogCount == 1)
				catalog = entityManager.GetBuffer<UnitCatalogItem>(catalogEntity, isReadOnly: true);
		}

		private bool TryConnect(World world)
		{
			if (_world == world && world != null && world.IsCreated)
				return true;

			if (_world != null)
				Disconnect();

			if (world == null || !world.IsCreated)
				return false;

			using var builder = new EntityQueryBuilder(Allocator.Temp);

			_cardsQuery = builder
				.WithAny<Player, GameState, UnitCatalogItem>()
				.WithNone<EnemyAI>()
				.Build(world.EntityManager);

			_world = world;
			return true;
		}

		private void Disconnect()
		{
			if (_world != null && _world.IsCreated)
				_cardsQuery.Dispose();

			_world = null;
			_cardsQuery = default;
		}
	}
}
