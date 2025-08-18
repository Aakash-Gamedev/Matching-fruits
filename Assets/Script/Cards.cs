using UnityEngine;
using UnityEngine.UI;
using PrimeTween;

public class Cards : MonoBehaviour {
    [SerializeField] private Image iconImage;

    public Sprite hiddeniconSprite;
    public Sprite iconSprite;
    public bool isSelected;
    public bool isMatched;          // <-- NEW
    public int cardIndex;           // <-- NEW (so we know which sprite to reload)
    public CardControlled Controller;

    public void OnCardClick() {
        if (isMatched) return; // Don't allow clicks on matched cards
        Controller.SetSelected(this);
    }

    public void SetIconsprite(Sprite sp, int index) {
        iconSprite = sp;
        cardIndex = index;
        if (iconImage != null) iconImage.sprite = hiddeniconSprite;
        isMatched = false;
        isSelected = false;
    }

    public void show() {
        Tween.Rotation(transform, new Vector3(0f, 180f, 0f), 0.2f);
        Tween.Delay(0.1f, () => iconImage.sprite = iconSprite);
        isSelected = true;
    }

    public void hide() {
        if (isMatched) return; // Don't flip back matched cards
        Tween.Rotation(transform, new Vector3(0f, 0f, 0f), 0.2f);
        Tween.Delay(0.1f, () => {
            iconImage.sprite = hiddeniconSprite;
            isSelected = false;
        });
    }

    public void LockMatched() {
        isMatched = true;
        isSelected = true;
        iconImage.sprite = iconSprite;
    }

    public void FitToCell(Vector2 cellSize, float fill = 0.85f) {
        if (iconImage == null) return;

        var iconRT = iconImage.rectTransform;
        iconImage.preserveAspect = true;

        float w = Mathf.Max(10f, cellSize.x * fill);
        float h = Mathf.Max(10f, cellSize.y * fill);

        iconRT.anchorMin = iconRT.anchorMax = new Vector2(0.5f, 0.5f);
        iconRT.pivot = new Vector2(0.5f, 0.5f);
        iconRT.sizeDelta = new Vector2(w, h);
        iconRT.anchoredPosition = Vector2.zero;
    }
}

