using System.Collections;
using UnityEngine;
using TMPro;

public class ConsciousnessTab : MonoBehaviour
{
    public TMP_Text basisLabel;
    public TMP_Text moralLabel, trustLabel, aggressionLabel, empathyLabel, fearLabel, faithLabel;
    public ConsciousCell moral, trust, aggression, empathy, fear, faith;

    void OnEnable()
    {
        StopAllCoroutines();
        int[] p = Preset();

        basisLabel.text = GameState.BasisName;
        Set(moral, moralLabel, "Мораль", p[0]);
        Set(trust, trustLabel, "Доверие", p[1]);
        Set(aggression, aggressionLabel, "Агрессия", p[2]);
        Set(empathy, empathyLabel, "Эмпатия", p[3]);
        Set(fear, fearLabel, "Страх", p[4]);
        faith.value = p[5].ToString();
        SetFaithLabel(p[5]);
        StartCoroutine(GlitchFaith(p[5]));
    }

    void OnDisable() { StopAllCoroutines(); }

    void Set(ConsciousCell cell, TMP_Text label, string name, int v)
    {
        if (cell) cell.value = v.ToString();
        if (label) label.text = $"{name} {v}";
    }

    void SetFaithLabel(int v) { if (faithLabel) faithLabel.text = $"Вера {v}"; }

    int[] Preset() => GameState.Basis switch
    {
        Basis.TitForTat => new int[] { 75, 60, 30, 70, 40, 50 },
        Basis.Friedman => new int[] { 45, 35, 65, 40, 55, 60 },
        _ => new int[] { 30, 45, 55, 45, 45, 55 }
    };

    public void ShowBasis()
    {
        string d = GameState.Basis switch
        {
            Basis.TitForTat => "Сотрудничает первым, далее зеркалит партнёра: на сотрудничество отвечает сотрудничеством, на предательство — предательством. Прощает, если партнёр возвращается к сотрудничеству.",
            Basis.Friedman => "Сотрудничает до первого предательства. После него наказывает необратимо: доверие не восстанавливается никогда.",
            _ => "Зеркалит партнёра, но иногда позволяет себе предательство. Непредсказуемость используется как инструмент."
        };
        ConsciousInfoPanel.Instance?.Show("Базис: " + GameState.BasisName, d + "\n\nОпределяет, как будут развиваться отношения и диалоги с другими.");
    }

    public void ShowMemory()
    {
        string d =
            $"Эпизодическая: {GameState.MemEpisodic}% — личные события и переживания, «что я делал и чувствовал».\n" +
            $"Семантическая: {GameState.MemSemantic}% — факты и знания о мире, «что я знаю».\n" +
            $"Процедурная: {GameState.MemProcedural}% — навыки и автоматизмы, «что я умею не думая».\n" +
            $"Эмоциональная: {GameState.MemEmotional}% — связь эмоций с событиями, «что я чувствовал по поводу».\n" +
            $"Автобиографическая: {GameState.MemAutobio}% — целостная история личности, «кто я».\n\n" +
            "Проценты показывают, какая часть каждого слоя уцелела. Пробелы воспринимаются как отсутствующие страницы собственной жизни.";
        ConsciousInfoPanel.Instance?.Show("Память", d);
    }

    IEnumerator GlitchFaith(int v)
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(Random.Range(2f, 6f));
            string g = "";
            for (int i = 0; i < 6; i++) g += (char)Random.Range(0x2580, 0x259F);
            if (faithLabel) faithLabel.text = "Вера " + g;
            yield return new WaitForSecondsRealtime(0.12f);
            SetFaithLabel(v);
        }
    }
}