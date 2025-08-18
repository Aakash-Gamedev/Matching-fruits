using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class CardControlled : MonoBehaviour {
    [SerializeField] Cards carePrefab;
    [SerializeField] Transform gridTransform;
    [SerializeField] Sprite[] sprites;

    [Header("Grid Settings")]
    [SerializeField] int rows = 2;
    [SerializeField] int columns = 3;
    [SerializeField] Vector2 spacing = new Vector2(10f, 10f);

    [Header("UI References")]
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] Button restartButton;

    [Header("Sound Effects")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip flipSound;
    [SerializeField] private AudioClip matchSound;
    [SerializeField] private AudioClip mismatchSound;
    [SerializeField] private AudioClip buttonSound;

    private List<Sprite> spritePairs;
    private List<Cards> spawnedCards = new List<Cards>();
    private GridLayoutGroup gridLayout;

    Cards firstSelected;
    Cards secondSelected;
    private int score = 0;

    [System.Serializable]
    public class CardState {
        public int cardIndex;
        public bool isMatched;
    }

    [System.Serializable]
    public class SaveData {
        public int score;
        public List<CardState> cards;
    }

    private void Start() {
        gridLayout = gridTransform.GetComponent<GridLayoutGroup>();
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);

        SetupGrid();
        LoadGame(); // Try to load saved data at start
    }

    public void SetupGrid() {
        score = 0;
        UpdateScoreUI();
        foreach (Transform child in gridTransform)
            Destroy(child.gameObject);
        spawnedCards.Clear();
        ConfigureGridLayout();
        PrepareSprites();
        CreateCards();
    }

    void ConfigureGridLayout() {
        if (gridLayout != null) {
            RectTransform rt = gridTransform.GetComponent<RectTransform>();
            float totalWidth = rt.rect.width;
            float totalHeight = rt.rect.height;

            float cellWidth = (totalWidth - spacing.x * (columns - 1)) / columns;
            float cellHeight = (totalHeight - spacing.y * (rows - 1)) / rows;

            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = columns;
            gridLayout.cellSize = new Vector2(cellWidth, cellHeight);
            gridLayout.spacing = spacing;
        }
    }

    private void PrepareSprites() {
        spritePairs = new List<Sprite>();
        int pairCount = Mathf.CeilToInt(rows * columns / 2f);

        for (int i = 0; i < pairCount; i++) {
            Sprite sp = sprites[i % sprites.Length];
            spritePairs.Add(sp);
            spritePairs.Add(sp);
        }
        ShuffleSprites(spritePairs);
    }

    void CreateCards() {
        for (int i = 0; i < rows * columns; i++) {
            Cards card = Instantiate(carePrefab, gridTransform);
            card.SetIconsprite(spritePairs[i], i);
            card.Controller = this;
            spawnedCards.Add(card);
        }
    }

    public void SetSelected(Cards Card) {
        if (Card.isSelected || Card.isMatched) return;
        PlaySfx(flipSound);
        Card.show();
        if (firstSelected == null) {
            firstSelected = Card;
            return;
        }
        if (secondSelected == null) {
            secondSelected = Card;
            StartCoroutine(CheckMatching(firstSelected, secondSelected));
            firstSelected = null;
            secondSelected = null;
        }
    }

    IEnumerator CheckMatching(Cards a, Cards b) {
        yield return new WaitForSeconds(0.3f);
        if (a.iconSprite == b.iconSprite) {
            a.LockMatched();
            b.LockMatched();
            AddScore(10);
            PlaySfx(matchSound);
        } else {
            a.hide();
            b.hide();
            AddScore(-5);
            PlaySfx(mismatchSound);
        }
        SaveGame();
    }

    void AddScore(int amount) {
        score += amount;
        if (score < 0) score = 0;
        UpdateScoreUI();
    }

    void UpdateScoreUI() {
        if (scoreText != null)
            scoreText.text = "Score: " + score.ToString();
    }

    void ShuffleSprites(List<Sprite> spriteList) {
        for (int i = spriteList.Count - 1; i > 0; i--) {
            int randomIndex = Random.Range(0, i + 1);
            Sprite temp = spriteList[i];
            spriteList[i] = spriteList[randomIndex];
            spriteList[randomIndex] = temp;
        }
    }

    public void RestartGame() {
        PlaySfx(buttonSound);
        SetupGrid();
        SaveGame(); // Fresh save on restart
    }

    private void PlaySfx(AudioClip clip) {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }

    // --- SAVE / LOAD ---
    void SaveGame() {
        SaveData data = new SaveData();
        data.score = score;
        data.cards = new List<CardState>();

        foreach (var card in spawnedCards) {
            CardState cs = new CardState();
            cs.cardIndex = card.cardIndex;
            cs.isMatched = card.isMatched;
            data.cards.Add(cs);
        }

        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString("CardSave", json);
        PlayerPrefs.Save();
    }

    void LoadGame() {
        if (!PlayerPrefs.HasKey("CardSave")) return;
        string json = PlayerPrefs.GetString("CardSave");
        SaveData data = JsonUtility.FromJson<SaveData>(json);
        if (data == null) return;

        score = data.score;
        UpdateScoreUI();

        for (int i = 0; i < data.cards.Count && i < spawnedCards.Count; i++) {
            var state = data.cards[i];
            var card = spawnedCards[i];
            card.SetIconsprite(sprites[state.cardIndex % sprites.Length], state.cardIndex);
            if (state.isMatched) {
                card.LockMatched();
            } else {
                card.hide();
            }
        }
    }
}


