using System;
using System.Collections;
using Falcon.Helpers.EventBus;
using UnityEngine;
using UnityEngine.UI;

namespace Falcon.Modules.UI.Profile.Runtime
{
    public class UIPvp : MonoBehaviour
    {
        public Button btnDuel;
        public Button btnDueling;
        private int _code;
        private IEnumerator wait5s;

        private void OnEnable()
        {
            btnDuel.gameObject.SetActive(true);
            btnDueling.gameObject.SetActive(false);
            btnDuel.onClick.RemoveAllListeners();
            btnDuel.onClick.AddListener(() =>
            {
                GameEvent<int>.Emit(Const.EVENT_DUEL_PVP, _code);
                btnDuel.gameObject.SetActive(false);
                btnDueling.gameObject.SetActive(true);
                wait5s = Wait5S();
                StartCoroutine(wait5s);
            });
        }

        private void OnDisable()
        {
            if (wait5s != null)
                StopCoroutine(wait5s);
        }

        IEnumerator Wait5S()
        {
            yield return new WaitForSeconds(5);
            btnDuel.gameObject.SetActive(true);
            btnDueling.gameObject.SetActive(false);
        }

        public void Setup(int code)
        {
            _code = code;
        }
    }
}