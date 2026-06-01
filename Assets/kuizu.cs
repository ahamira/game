using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class QuizGame : MonoBehaviour
{
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI resultText;
    public Button choiceA;
    public Button choiceB;

    private int currentQuestionIndex = 0; // 今何問目か

    // 問題データのリスト
    string[] questions = { "太陽系で一番大きいのは？", "赤い惑星といえば？" };
    string[] answersA = { "木星", "火星" }; // 正解
    string[] answersB = { "地球", "金星" }; // ハズレ

    void Start()
    {
        ShowQuestion();
    }

    void ShowQuestion()
    {
        resultText.text = "";
        // 今の番号の問題を表示
        questionText.text = questions[currentQuestionIndex];
        choiceA.GetComponentInChildren<TextMeshProUGUI>().text = answersA[currentQuestionIndex];
        choiceB.GetComponentInChildren<TextMeshProUGUI>().text = answersB[currentQuestionIndex];

        // ボタンのクリックイベント（一度リセットしてから登録）
        choiceA.onClick.RemoveAllListeners();
        choiceB.onClick.RemoveAllListeners();
        
        choiceA.onClick.AddListener(() => OnAnswer(true));  // Aは正解
        choiceB.onClick.AddListener(() => OnAnswer(false)); // Bは不正解
    }

    void OnAnswer(bool isCorrect)
    {
        if (isCorrect)
        {
            resultText.text = "正解！";
            // 1秒後に次の問題へ（ちょっとしたテクニック）
            Invoke("NextQuestion", 1.0f);
        }
        else
        {
            resultText.text = "ハズレ！もう一度選んでね";
        }
    }

    void NextQuestion()
    {
        currentQuestionIndex++; // 問題番号を増やす

        // まだ問題があれば表示、なければ終了
        if (currentQuestionIndex < questions.Length)
        {
            ShowQuestion();
        }
        else
        {
            questionText.text = "全問終了！";
            choiceA.gameObject.SetActive(false); // ボタンを隠す
            choiceB.gameObject.SetActive(false);
        }
    }
}
