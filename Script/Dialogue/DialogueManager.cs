using UnityEngine;
using System.Collections;

namespace DistortionProtocol
{
    public class DialogueManager : MonoBehaviour
    {
        public static DialogueManager Instance { get; private set; }

        private DialogueUI dialogueUI;
        private System.Action onConfirm;
        private System.Action onCancel;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            dialogueUI = FindObjectOfType<DialogueUI>();
            if (dialogueUI == null)
            {
                GameObject uiObj = new GameObject("DialogueUI");
                dialogueUI = uiObj.AddComponent<DialogueUI>();
                dialogueUI.BuildUI();
            }
            dialogueUI.gameObject.SetActive(false);
        }

        public void ShowDialogue(DialogueData data)
        {
            if (data == null) return;
            GameManager.Instance.SetState(GameState.Dialogue);
            dialogueUI.gameObject.SetActive(true);
            dialogueUI.StartDialogue(data, () =>
            {
                dialogueUI.gameObject.SetActive(false);
                EventBus.RaiseDialogueEnded();
                GameManager.Instance.SetState(GameState.Exploration);
            });
            EventBus.RaiseDialogueStarted(data.name);
        }

        public void ShowConfirmation(string message, System.Action onYes, System.Action onNo)
        {
            GameManager.Instance.SetState(GameState.Dialogue);
            dialogueUI.gameObject.SetActive(true);
            onConfirm = onYes;
            onCancel = onNo;
            dialogueUI.ShowConfirmation(message, OnConfirmChoice, OnCancelChoice);
        }

        private void OnConfirmChoice()
        {
            dialogueUI.gameObject.SetActive(false);
            EventBus.RaiseDialogueEnded();
            onConfirm?.Invoke();
        }

        private void OnCancelChoice()
        {
            dialogueUI.gameObject.SetActive(false);
            EventBus.RaiseDialogueEnded();
            onCancel?.Invoke();
        }
    }
}
