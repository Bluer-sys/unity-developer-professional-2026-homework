using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using UnityEngine;

namespace Game
{
	public sealed class CardsPresenter : MonoBehaviour
	{
		[SerializeField] private UnitCardPresenter[] _cards;

		private readonly Dictionary<UnitType, int> _prices = new();
		private World _world;
		private EntityQuery _cardsQuery;
		private Entity _player;
		private Entity _gameState;

		private void OnEnable()
		{
			foreach (UnitCardPresenter card in _cards)
				card.enabled = true;
		}

		private void OnDisable()
		{
			Disconnect();

			foreach (UnitCardPresenter card in _cards)
			{
				if (card != null)
					card.enabled = false;
			}
		}

		private void Update()
		{
			foreach (UnitCardPresenter card in _cards)
			{
				if (card.ConsumeClick())
					RequestPurchase(card.UnitType);
			}
		}

		private void LateUpdate()
		{
			EntityManager entityManager = default;
			bool isRunning = false;
			TeamType team = default;
			Entity playerBase = Entity.Null;
			Entity enemyBase = Entity.Null;
			int money = 0;

			if (TryConnect())
			{
				entityManager = _world.EntityManager;
				ReadEntities(entityManager);

				if (_player != Entity.Null && _gameState != Entity.Null)
				{
					money = entityManager.GetComponentData<Money>(_player).value;
					isRunning = entityManager.GetComponentData<GameState>(_gameState).IsRunning;
					team = entityManager.GetComponentData<Team>(_player).value;
					playerBase = entityManager.GetComponentData<PlayerBase>(_player).value;
					enemyBase = entityManager.GetComponentData<EnemyBaseTarget>(_player).value;
				}
			}

			foreach (UnitCardPresenter card in _cards)
			{
				if (!_prices.TryGetValue(card.UnitType, out int price))
				{
					card.SetUnavailable(isVisible: _gameState == Entity.Null);
					continue;
				}

				bool canPurchase = UnitUseCase.CanPurchase(entityManager, isRunning, team,
					playerBase, enemyBase, money, price);
				card.Refresh(money, price, canPurchase);
			}
		}

		private void ReadEntities(EntityManager entityManager)
		{
			_player = Entity.Null;
			_gameState = Entity.Null;
			_prices.Clear();

			Entity catalog = Entity.Null;
			int gameStateCount = 0;
			int catalogCount = 0;

			using NativeArray<Entity> entities = _cardsQuery.ToEntityArray(Allocator.Temp);
			foreach (Entity entity in entities)
			{
				if (entityManager.HasComponent<Player>(entity))
					_player = entity;

				if (entityManager.HasComponent<GameState>(entity))
				{
					_gameState = entity;
					gameStateCount++;
				}

				if (entityManager.HasBuffer<UnitCatalogItem>(entity))
				{
					catalog = entity;
					catalogCount++;
				}
			}

			if (gameStateCount != 1)
			{
				_gameState = Entity.Null;
				return;
			}

			if (catalogCount != 1)
				return;

			foreach (UnitCatalogItem item in entityManager.GetBuffer<UnitCatalogItem>(catalog, isReadOnly: true))
				_prices[item.unitType] = item.price;
		}

		private bool TryConnect()
		{
			World world = World.DefaultGameObjectInjectionWorld;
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
			_player = Entity.Null;
			_gameState = Entity.Null;
			_prices.Clear();
		}

		private void RequestPurchase(UnitType unitType)
		{
			if (_world == null || !_world.IsCreated || _world != World.DefaultGameObjectInjectionWorld)
				return;

			EntityManager entityManager = _world.EntityManager;
			if (!entityManager.Exists(_player) ||
				!entityManager.HasComponent<GameState>(_gameState) ||
				!entityManager.GetComponentData<GameState>(_gameState).IsRunning)
				return;

			entityManager.GetBuffer<PurchaseUnitRequest>(_player).Add(new PurchaseUnitRequest { unitType = unitType });
		}
	}
}
