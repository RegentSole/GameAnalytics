using UnityEngine;
using UnityEngine.UI;
using GameAnalyticsSDK;

public class AnalyticsDemo : MonoBehaviour
{
    public Button buttonGameStart;
    public Button buttonLevelStart;
    public Button buttonWeaponEquip;
    public Button buttonEnemyDefeat;
    public Button buttonCoinCollect;

    void Start()
    {
        GameAnalytics.Initialize();

        if (buttonGameStart != null)
            buttonGameStart.onClick.AddListener(OnGameStartClicked);
        if (buttonLevelStart != null)
            buttonLevelStart.onClick.AddListener(OnLevelStartClicked);
        if (buttonWeaponEquip != null)
            buttonWeaponEquip.onClick.AddListener(OnWeaponEquipClicked);
        if (buttonEnemyDefeat != null)
            buttonEnemyDefeat.onClick.AddListener(OnEnemyDefeatClicked);
        if (buttonCoinCollect != null)
            buttonCoinCollect.onClick.AddListener(OnCoinCollectClicked);
    }

    // 1. Событие: запуск игры
    void OnGameStartClicked()
    {
        GameAnalytics.NewDesignEvent("game:start");
        Debug.Log("[Analytics] Отправлено событие: game:start");
    }

    // 2. Событие: начало уровня
    void OnLevelStartClicked()
    {
        GameAnalytics.NewDesignEvent("level:start:1");
        Debug.Log("[Analytics] Отправлено событие: level:start:1");
    }

    // 3. Событие: экипировка оружия
    void OnWeaponEquipClicked()
    {
        GameAnalytics.NewDesignEvent("weapon:equip:sword");
        Debug.Log("[Analytics] Отправлено событие: weapon:equip:sword");
    }

    // 4. Событие: победа над врагом
    void OnEnemyDefeatClicked()
    {
        GameAnalytics.NewDesignEvent("enemy:defeat:dragon");
        Debug.Log("[Analytics] Отправлено событие: enemy:defeat:dragon");
    }

    // 5. Событие: сбор ресурса (с числовым значением)
    void OnCoinCollectClicked()
    {
        int coinsAmount = Random.Range(1, 10);
        GameAnalytics.NewDesignEvent("resource:collect:coin", coinsAmount);
        Debug.Log($"[Analytics] Отправлено событие: resource:collect:coin со значением {coinsAmount}");
    }
}