using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game
{
	public sealed class UnitCardView : MonoBehaviour
	{
		[field: SerializeField] public UnitType UnitType { get; private set; }
		[SerializeField] private TMP_Text _progress;
		[SerializeField] private ProgressBarPro _progressBar;
		[SerializeField] private Button _button;

		public bool IsClicked { get; private set; }

		private void OnEnable()
		{
			_button.interactable = false;
			_button.onClick.AddListener(HandleClick);
		}

		private void OnDisable()
		{
			_button.onClick.RemoveListener(HandleClick);
			_button.interactable = false;
			IsClicked = false;
		}

		public bool ConsumeClick()
		{
			bool wasClicked = IsClicked;
			IsClicked = false;
			return wasClicked;
		}

		public void Refresh(int money, int price, bool canPurchase)
		{
			float progress = price == 0 ? 1f : Mathf.Clamp01((float)money / price);
			SetState(true, $"{money}/{price}", progress, canPurchase);
		}

		public void SetUnavailable(bool isVisible)
		{
			SetState(isVisible, string.Empty, 0f, false);
		}

		private void SetState(bool isVisible, string caption, float progress, bool canPurchase)
		{
			if (gameObject.activeSelf != isVisible)
				gameObject.SetActive(isVisible);

			_progress.text = caption;
			_progressBar.SetValue(progress);
			_button.interactable = canPurchase;
		}

		private void HandleClick()
		{
			if (_button.IsInteractable())
				IsClicked = true;
		}
	}
}
