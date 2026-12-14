using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PESDISASTER
{
    [Tooltip("タイトルシーンの管理を行うクラス")]
    public class TitleManager : MonoBehaviour
    {
        [SerializeField, Tooltip("遷移演出用UIを管理するクラス")]
        private TransitionUIManager _transitionUIManager;
        [SerializeField, Tooltip("タイトルUIを管理するクラス")]
        private TitleUIManager _titleUIManager;

        [Tooltip("アニメーター")]
        private Animator _animator;

        [Tooltip("タイトルアウトロトリガーのID")]
        private int _titleOutroTriggerID = Animator.StringToHash("OnOutro");

        [Tooltip("イントロアニメーションの時間")]
        private float _introAnimDuration = 2f;
        [Tooltip("アウトロアニメーションの時間")]
        private float _outroAnimDuration = 1.5f;

        /// <summary>
        /// 初期設定を行うメソッド
        /// </summary>
        private void Start()
        {
            _animator = GetComponent<Animator>();

            // --- クリックイベントにリスナーを追加 ---
            _titleUIManager.StartButton.onClick.AddListener(MoveStage);
            _titleUIManager.ExitButton.onClick.AddListener(Exit);
            _titleUIManager.ChangeLanguageButton[0].onClick.AddListener(() => LocalizationManager.Instance.ChangeLanguage("English"));
            _titleUIManager.ChangeLanguageButton[1].onClick.AddListener(() => LocalizationManager.Instance.ChangeLanguage("Chinese"));
            _titleUIManager.ChangeLanguageButton[2].onClick.AddListener(() => LocalizationManager.Instance.ChangeLanguage("Japanese"));

            StartCoroutine(GameStartCoroutine());
        }

        /// <summary>
        /// シーン遷移を行うメソッド
        /// </summary>
        private void MoveStage()
        {
            AudioManager.Instance.PlaySE("Click");

            StartCoroutine(StageTransitionCoroutine());
        }

        /// <summary>
        /// ゲーム開始時の演出を行うコルーチン
        /// </summary>
        /// <returns></returns>
        private IEnumerator GameStartCoroutine()
        {
            AudioManager.Instance.PlayBGM("Title");
            _titleUIManager.ChangeEnabled(false);
            UIGeneralManager.Instance.SetActiveChildUI(_transitionUIManager.transform, true);
            yield return new WaitForSeconds(_introAnimDuration);
            UIGeneralManager.Instance.SetActiveChildUI(_transitionUIManager.transform, false);
            _titleUIManager.ChangeEnabled(true);
        }

        /// <summary>
        /// ステージ遷移時の演出を行うコルーチン
        /// </summary>
        /// <returns></returns>
        private IEnumerator StageTransitionCoroutine()
        {
            AudioManager.Instance.StopBGM();
            _titleUIManager.ChangeEnabled(false);
            UIGeneralManager.Instance.SetActiveChildUI(_transitionUIManager.transform, true);
            _animator.SetTrigger(_titleOutroTriggerID);
            yield return new WaitForSeconds(_outroAnimDuration);
            SceneManager.LoadScene("Stage");
        }

        /// <summary>
        /// ゲーム終了時の演出を行うコルーチン
        /// </summary>
        /// <returns></returns>
        private IEnumerator GameExitCoroutine()
        {
            AudioManager.Instance.StopBGM();
            _titleUIManager.ChangeEnabled(false);
            UIGeneralManager.Instance.SetActiveChildUI(_transitionUIManager.transform, true);
            _animator.SetTrigger(_titleOutroTriggerID);
            yield return new WaitForSeconds(_outroAnimDuration);

            // --- アプリ終了 ------------------------------------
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

            StartCoroutine(GameExitCoroutine());
        }
    }
}