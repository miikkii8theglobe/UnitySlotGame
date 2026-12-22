using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReelController : MonoBehaviour
{
    [Header("Reel Visual")]
    public Image reelImage;
    public float spinInterval = 0.07f;

    public int CurrentSymbolIndex { get; private set; }
    public bool IsSpinning { get; private set; }

    private Coroutine spinRoutine;

    public void SetSymbol(int index, Sprite sprite)
    {
        CurrentSymbolIndex = index;
        if (reelImage != null && sprite != null)
        {
            reelImage.sprite = sprite;
        }
    }

    public void StartSpin(List<SymbolData> symbols)
    {
        if (symbols == null || symbols.Count == 0) return;
        StopSpin();
        IsSpinning = true;
        spinRoutine = StartCoroutine(SpinLoop(symbols));
    }

    public void StopAtSymbol(int targetIndex, List<SymbolData> symbols)
    {
        StopSpin();
        if (symbols == null || symbols.Count == 0) return;
        int clamped = Mathf.Clamp(targetIndex, 0, symbols.Count - 1);
        SetSymbol(clamped, symbols[clamped].sprite);
        IsSpinning = false;
    }

    private void StopSpin()
    {
        if (spinRoutine != null)
        {
            StopCoroutine(spinRoutine);
            spinRoutine = null;
        }
    }

    private IEnumerator SpinLoop(List<SymbolData> symbols)
    {
        int i = Random.Range(0, symbols.Count);
        while (true)
        {
            i = (i + 1) % symbols.Count;
            SetSymbol(i, symbols[i].sprite);
            yield return new WaitForSeconds(spinInterval);
        }
    }
}

