using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PESDISASTER
{
    /// <summary>
    /// タイトルシーンの管理クラス
    /// </summary>
    public class TitleManager : MonoBehaviour
    {
        [SerializeField, Tooltip("遷移演出用UIを管理するクラス")]
        private TransitionUIManager _transitionUIManager;
        [SerializeField, Tooltip("タイトルUIを管理するクラス")]
        private TitleUIManager _titleUIManager;

        /// <summary>
        /// アニメーターを参照する変数
        /// </summary>
        private Animator _animator;

        /// <summary>
        /// アニメーターのタイトルアウトロトリガーを参照する変数
        /// </summary>
        private int _titleOutroTriggerID = Animator.StringToHash("OnOutro");

        /// <summary>
        /// イントロアニメーションの時間を参照する変数
        /// </summary>
        private float _introAnimDuration = 2f;
        /// <summary>
        /// アウトロアニメーションの時間を参照する変数
        /// </summary>
        private float _outroAnimDuration = 1.5f;

        /// <summary>
        /// 初期設定を行う関数
        /// </summary>
        private void Start()
        {
            // コンポーネント登録
            _animator = GetComponent<Animator>();

            // --- クリックイベントにリスナーを追加 ---
            // スタートボタンがクリックされたとき、MoveStage関数を呼び出すように設定
            _titleUIManager.StartButton.onClick.AddListener(MoveStage);
            // ゲーム終了ボタンがクリックされたとき、Exit関数を呼び出すように設定
            _titleUIManager.ExitButton.onClick.AddListener(Exit);
            // 言語変更ボタンがクリックされたとき、指定の言語変更関数を呼び出すように設定
            _titleUIManager.ChangeLanguageButton[0].onClick.AddListener(() => LocalizationManager.Instance.ChangeLanguage("English"));
            // 言語変更ボタンがクリックされたとき、指定の言語変更関数を呼び出すように設定
            _titleUIManager.ChangeLanguageButton[1].onClick.AddListener(() => LocalizationManager.Instance.ChangeLanguage("Chinese"));
            // 言語変更ボタンがクリックされたとき、指定の言語変更関数を呼び出すように設定
            _titleUIManager.ChangeLanguageButton[2].onClick.AddListener(() => LocalizationManager.Instance.ChangeLanguage("Japanese"));

            // ゲーム開始のコルーチンを開始
            StartCoroutine(GameStartCoroutine());
        }

        /// <summary>
        /// シーン遷移を行う関数
        /// </summary>
        public void MoveStage()
        {
            AudioManager.Instance.PlaySE("Click");

            // ステージ遷移のコルーチンを開始
            StartCoroutine(StageTransitionCoroutine());
        }

        /// <summary>
        /// ゲーム開始時の演出を行うコルーチン関数
        /// </summary>
        /// <returns></returns>
        private IEnumerator GameStartCoroutine()
        {
            // 指定のBGMを再生
            AudioManager.Instance.PlayBGM("Title");
            // タイトルUIのボタン・イベントトリガーのアクセスをオフにする
            _titleUIManager.ChangeEnabled(false);
            // 遷移演出用UIを表示
            UIGeneralManager.Instance.SetActiveChildUI(_transitionUIManager.transform, true);
            // イントロアニメーションの時間だけ待機
            yield return new WaitForSeconds(_introAnimDuration);
            // 演出用UIを非表示
            UIGeneralManager.Instance.SetActiveChildUI(_transitionUIManager.transform, false);
            // タイトルUIのボタン・イベントトリガーのアクセスをオンにする
            _titleUIManager.ChangeEnabled(true);
        }

        /// <summary>
        /// ステージ遷移時の演出を行うコルーチン
        /// </summary>
        /// <returns></returns>
        private IEnumerator StageTransitionCoroutine()
        {
            // --- メインステージへの遷移演出を行う ---
            // BGMを停止
            AudioManager.Instance.StopBGM();
            // 最初はタイトルUIのボタン・イベントトリガーのアクセスをオフにする
            _titleUIManager.ChangeEnabled(false);
            // 遷移演出用UIを表示
            UIGeneralManager.Instance.SetActiveChildUI(_transitionUIManager.transform, true);
            // タイトルアウトロトリガーを発動
            _animator.SetTrigger(_titleOutroTriggerID);
            // アウトロアニメーションの時間だけ待機
            yield return new WaitForSeconds(_outroAnimDuration);
            // ステージシーンに遷移
            SceneManager.LoadScene("Stage");
        }

        /// <summary>
        /// ゲーム終了時の演出を行うコルーチン
        /// </summary>
        /// <returns></returns>
        private IEnumerator GameExitCoroutine()
        {
            // --- ゲーム終了の演出を行う ---
            // BGMを停止
            AudioManager.Instance.StopBGM();
            // タイトルUIのボタン・イベントトリガーのアクセスをオフにする
            _titleUIManager.ChangeEnabled(false);
            // 遷移演出用UIを表示
            UIGeneralManager.Instance.SetActiveChildUI(_transitionUIManager.transform, true);
            // タイトルアウトロトリガーを発動
            _animator.SetTrigger(_titleOutroTriggerID);
            // アウトロアニメーションの時間だけ待機
            yield return new WaitForSeconds(_outroAnimDuration);

            // アプリ終了 ---
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        /// <summary>
        /// ゲーム終了の処理を行う関数
        /// </summary>
        private void Exit()
        {
            AudioManager.Instance.PlaySE("Click");

            // ゲーム終了のコルーチンを開始
            StartCoroutine(GameExitCoroutine());
        }
    }
}