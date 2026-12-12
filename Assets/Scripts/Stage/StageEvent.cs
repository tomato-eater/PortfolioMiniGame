using UnityEngine;

namespace KTC.Stage
{
    /// <summary>
    /// ステージの一番後ろが見えなくなったら呼ばれる
    /// </summary>
    public class StageEvent : MonoBehaviour
    {
        [SerializeField] private StageController _stageController = null;

        private void Update()
        {
            if(transform.position.x <= Common.Consts.BORDERLINE)
            {
                if (_stageController == null)
                {
                    Debug.LogError($"{gameObject.name} に StageController が未割当");
                    return;
                }

                _stageController.ActiveChanger(false);
            }
        }
    }
}