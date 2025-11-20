using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;



public class GameControl : MonoBehaviour
{
    public static GameControl Instatnce { get; private set; }

    [SerializeField] private int knifeCount; // کل چاقوهایی که داری
    [SerializeField] private Vector2 KnifeSpawnPosition;
    [SerializeField] private GameObject knifeObject;

    public GameUI GameUI { get; private set; }

    private int knivesThrown = 0; // شمارش چاقوهای پرتاب شده

    private void Awake()
    {
        Instatnce = this;
        GameUI = GetComponent<GameUI>();
    }

    private void Start()
    {
        // نمایش تعداد کل چاقوها در UI
        GameUI.SetInitialDisplayedKnifeCount(knifeCount);
        SpawnKnife();
    }

    // این تابع وقتی صدا زده میشه که چاقو واقعا به هدف بخوره
    public void OnSuccessfulKnifeHit()
    {
        // ۱. کم کردن آیکون از UI
        GameUI.DecrementDisplayedKnifeCount();

        // ۲. آیا هنوز چاقویی برای پرتاب مونده؟
        if (knifeCount > 0)
        {
            SpawnKnife();
        }
        else
        {
            // چاقوها تموم شد -> برد
            StartGameOverSequence(true);
        }
    }

    private void SpawnKnife()
    {
        knifeCount--; // یکی از "موجودی" کم کن
        Instantiate(knifeObject, KnifeSpawnPosition, Quaternion.identity);
    }
    
    // بقیه کدها مثل قبل (StartGameOverSequence و ...)
    public void StartGameOverSequence(bool win)
    {
        StartCoroutine(GameOverSequenceCoroutine(win));
    }

    private IEnumerator GameOverSequenceCoroutine(bool win)
    {
        if (win)
        {
            yield return new WaitForSecondsRealtime(0.3f);
            GameUI.ShowRestartButton();
        }
        else
        {
            GameUI.ShowRestartButton();
        }
    }
    
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}













// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.SceneManagement;

// [RequireComponent(typeof(GameUI))]
// public class GameControl : MonoBehaviour
// {
//     public static GameControl Instatnce { get; private set; }

//     [SerializeField]
//     private int knifeCount;

//     [Header("Knife Spawning")]
//     [SerializeField]
//     private Vector2 KnifeSpawnPosition;
//     [SerializeField]
//     private GameObject knifeObject;

//     public GameUI GameUI { get; private set; }

//     private void Awake()
//     {
//         Instatnce = this;
//         GameUI = GetComponent<GameUI>();
//     }

//     private void Start()
//     {
//         GameUI.SetInitialDisplayedKnifeCount(knifeCount);
//         SpawnKnife();
//     }

//     public void OnSuccessfulKnifeHit()
//     {
//         // نکته: بهتره اینجا رنگ آیکون چاقو رو هم تغییر بدی تا UI آپدیت بشه
//         GameUI.DecrementDisplayedKnifeCount(); 

//         if (knifeCount > 0)
//         {
//             SpawnKnife();
//         }
//         else
//         {
//             // چاقوها تموم شد -> بازیکن برنده است
//             StartGameOverSequence(true);
//         }
//     }

//     private void SpawnKnife()
//     {
//         knifeCount--;
//         Instantiate(knifeObject, KnifeSpawnPosition, Quaternion.identity);
//     }

//     public void StartGameOverSequence(bool win)
//     {
//         StartCoroutine("GameOverSequenceCoroutine", win);
//     }

//     private IEnumerator GameOverSequenceCoroutine(bool win)
//     {
//         if (win)
//         {
//             // وقفه کوتاه برای اینکه آخرین چاقو به کنده بخوره و حس پیروزی منتقل بشه
//             yield return new WaitForSecondsRealtime(0.3f);
            
//             // *** تغییر اصلی اینجاست ***
//             // حالا حتی اگر برنده بشه هم دکمه نمایش داده میشه
//             GameUI.ShowRestartButton();
//         }
//         else
//         {
//             GameUI.ShowRestartButton();
//         }
//     }

//     public void RestartGame()
//     {
//         SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Single);
//     }
// }