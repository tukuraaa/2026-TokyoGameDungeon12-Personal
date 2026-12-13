using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PESDISASTER
{
    [Tooltip("タイトルシーンのUIを管理するクラス")]
    public class TitleUIManager : MonoBehaviour, IPointerEnterHandler
    {
        /// <summary>
        /// スタートボタンを参照する変数
        /// </summary>
        public Button StartButton;
        /// <summary>
        /// ゲーム終了ボタンを参照する変数
        /// </summary>
        public Button ExitButton;
        /// <summary>
        /// 言語変更ボタンを参照する変数配列
        /// </summary>
        public Button[] ChangeLanguageButton;

        /// <summary>
        /// ボタン・イベントトリガーなどのアクセスを管理する関数
        /// </summary>
        /// <param name="isEnabled"></param>
        public void ChangeEnabled(bool isEnabled)
        {
            // --- ボタン・ボタンイベントのアクセスを管理する ---
            // スタートボタンのオンオフを管理する
            StartButton.enabled = isEnabled;
            // ゲーム終了ボタンのオンオフを管理する
            ExitButton.enabled = isEnabled;
            // 言語変更ボタンの配列内のすべてのボタンを順番に処理
            foreach (Button button in ChangeLanguageButton)
            {
                // 言語変更ボタンのオンオフを管理する
                button.enabled = isEnabled;
            }
        }

        /// <summary>
        /// ボタンを選択した際に起動するメソッド
        /// </summary>
        /// <param name="eventData">ポインター情報</param>
        public void OnPointerEnter(PointerEventData eventData)
        {
            // カーソルが現在触れているオブジェクトを取得
            GameObject hitObject = eventData.pointerEnter;

            if (hitObject == null) return;

            // 触れたオブジェクト自身、またはその親階層にButtonが付いているか判定
            Button targetButton = hitObject.GetComponentInParent<Button>();

            // Buttonが見つかったかつボタンが有効な場合のみ音を鳴らす
            if (targetButton != null && targetButton.enabled)
            {
                AudioManager.Instance.PlaySE("Cursor");
            }
        }
    }
}