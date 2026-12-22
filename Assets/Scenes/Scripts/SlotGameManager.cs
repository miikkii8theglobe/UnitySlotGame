using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SlotGameManager : MonoBehaviour
{
    [Header("Symbols (Size 3 or 4)")]
    public List<SymbolData> symbols = new List<SymbolData>();

    [Header("Reels")]
    public ReelController[] reels; // Reel_1, Reel_2, Reel_3
    public float[] stopDelays = { 0.8f, 1.25f, 1.7f };

    [Header("Lever Toggle (2 Frames)")]
    public Image leverImage; // Optional: assign Lever Image, or leave blank to use SpinButton's Image
    public Sprite leverUpSprite;
    public Sprite leverDownSprite;
    public float leverHoldTime = 0.22f;

    [Header("Economy & UI")]
    public int startingCredits = 500;
    public int betAmount = 50;
    public Button spinButton;
    public TMP_Text creditsText;
    public TMP_Text betText;
    public TMP_Text statusText;

    [Header("Audio (Optional for now)")]
    public AudioSource sfxSource;
    public AudioClip spinClip;
    public AudioClip stopClip;
    public AudioClip winClip;
    public AudioClip loseClip;

    private int credits;
    private bool isBusy;

    private void Start()
    {
        credits = startingCredits;
        UpdateUI();

        if (spinButton != null)
        {
            spinButton.onClick.AddListener(OnSpinClicked);
        }

        if (reels != null && symbols.Count > 0)
        {
            for (int i = 0; i < reels.Length; i++)
            {
                int idx = i % symbols.Count;
                reels[i].SetSymbol(idx, symbols[idx].sprite);
            }
        }
    }

    public void OnSpinClicked()
    {
        if (isBusy) return;
        Debug.Log("SPIN CLICKED");

        if (credits < betAmount)
        {
            SetStatus("Not enough credits!");
            return;
        }

        StartCoroutine(SpinSequence());
    }

    private IEnumerator SpinSequence()
    {
        isBusy = true;
        SetButtonInteractable(false);

        credits -= betAmount;
        UpdateUI();
        SetStatus("Good luck!");

        PlaySound(spinClip);
        StartCoroutine(AnimateLever());

        foreach (var reel in reels)
        {
            reel.StartSpin(symbols);
        }

        int[] results = new int[reels.Length];
        float elapsed = 0f;
        int nextToStop = 0;

        float maxDelay = 0f;
        foreach (float d in stopDelays)
        {
            if (d > maxDelay) maxDelay = d;
        }

        while (elapsed < maxDelay)
        {
            elapsed += Time.deltaTime;
            for (int i = nextToStop; i < reels.Length; i++)
            {
                float delay = i < stopDelays.Length ? stopDelays[i] : 0.8f + i * 0.4f;
                if (elapsed >= delay)
                {
                    results[i] = Random.Range(0, symbols.Count);
                    reels[i].StopAtSymbol(results[i], symbols);
                    PlaySound(stopClip);
                    nextToStop = i + 1;
                }
            }
            yield return null;
        }

        EvaluateWin(results);
        UpdateUI();

        SetButtonInteractable(true);
        isBusy = false;
    }

    private void EvaluateWin(int[] results)
    {
        if (results.Length == 0) return;

        int first = results[0];
        bool allMatch = true;
        for (int i = 1; i < results.Length; i++)
        {
            if (results[i] != first)
            {
                allMatch = false;
                break;
            }
        }

        if (allMatch)
        {
            int payout = betAmount * symbols[first].payoutMultiplier;
            credits += payout;
            SetStatus($"JACKPOT! +{payout}");
            PlaySound(winClip);
        }
        else
        {
            SetStatus("Try again!");
            PlaySound(loseClip);
        }
    }

    private IEnumerator AnimateLever()
    {
        Image target = leverImage != null ? leverImage : (spinButton != null ? spinButton.image : null);
        if (target == null || leverDownSprite == null)
            yield break;

        Sprite original = target.sprite;
        target.sprite = leverDownSprite;
        yield return new WaitForSeconds(leverHoldTime);
        target.sprite = leverUpSprite != null ? leverUpSprite : original;
    }

    private void PlaySound(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    private void SetButtonInteractable(bool state)
    {
        if (spinButton != null) spinButton.interactable = state;
    }

    private void SetStatus(string msg)
    {
        if (statusText != null) statusText.text = msg;
    }

    private void UpdateUI()
    {
        if (creditsText != null) creditsText.text = $"Credits: {credits}";
        if (betText != null) betText.text = $"Bet: {betAmount}";
    }
}

