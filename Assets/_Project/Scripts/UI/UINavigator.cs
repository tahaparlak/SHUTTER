using System.Collections.Generic;
using UnityEngine;

// Ekran yığını: yeni ekran açılınca alttaki gizlenir, GERİ/Esc bir öncekine döner. Ana menü ve duraklatma aynı düzeni kullanır.
public class UINavigator : MonoBehaviour
{
    private readonly Stack<UIScreen> stack = new Stack<UIScreen>();
    public int Depth => stack.Count;

    public void Open(UIScreen screen)
    {
        if (stack.Count > 0) stack.Peek().Hide();
        stack.Push(screen);
        screen.Show();
    }

    public void Back()
    {
        if (stack.Count == 0) return;
        stack.Pop().Hide();
        Sfx.Play(SfxId.UIBack);
        if (stack.Count > 0) stack.Peek().Show(); // son seçili düğmesini hatırlar
    }

    public void CloseAll()
    {
        while (stack.Count > 0) stack.Pop().Hide();
    }
}
