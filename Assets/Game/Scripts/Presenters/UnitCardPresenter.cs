using System;
using UnityEngine;

namespace Game
{
	public sealed class UnitCardPresenter : MonoBehaviour
	{
		public event Action<UnitType> PurchaseRequested;

		[field: SerializeField] public UnitType UnitType { get; private set; }
		[SerializeField] private UnitCardView _view;

		private void OnEnable()
		{
			_view.OnClicked += RequestPurchase;
			_view.SetInteractable(false);
		}

		private void OnDisable()
		{
			_view.OnClicked -= RequestPurchase;
			_view.SetInteractable(false);
		}

		public void Refresh(int money, int price, bool canSpawn)
		{
			float progress = price == 0 ? 1f : Mathf.Clamp01((float)money / price);
			bool canPurchase = UnitUseCase.CanPurchase(canSpawn, money, price);

			_view.SetVisible(true);
			_view.SetProgress($"{money}/{price}", progress);
			_view.SetInteractable(canPurchase);
		}

		public void SetUnavailable(bool isVisible)
		{
			_view.SetVisible(isVisible);
			_view.SetProgress(string.Empty, 0f);
			_view.SetInteractable(false);
		}

		private void RequestPurchase()
		{
			PurchaseRequested?.Invoke(UnitType);
		}
	}
}
