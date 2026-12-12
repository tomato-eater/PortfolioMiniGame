using System.Collections.Generic;
using UnityEngine;

namespace KTC.Stage
{
    /// <summary>
    /// ステージを管理するクラス
    /// </summary>
    public class StageManager : MonoBehaviour
    {
        [SerializeField, Min(0)] private float _initialMoveSpeed = 5;

        [SerializeField, Min(1)] private int _stageMaximumNumber = 5;

        [SerializeField] private BackGroundController _backGroundController = null;

        [SerializeField] private StageController _startStage = null;

        [SerializeField] private StageList _stageList = null;

        private List<StageController> _standByStage = new();

        private List<StageController> _usingStage = new();

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            if (!_backGroundController)
            {
                Debug.LogError($"{gameObject.name} に BackGroundController が未割当", this);
                return;
            }

            //ステージの生成・登録
            foreach (GameObject stage in _stageList.Stage)
            {
                GameObject stageObject = Instantiate(stage);
                stageObject.transform.position = Vector3.zero;
                stageObject.SetActive(false);

                if(stageObject.TryGetComponent(out StageController stageController))
                {
                    _standByStage.Add(stageController);
                }
                else
                {
                    Debug.LogWarning($"{stageObject.name} に StageController が未割当");
                    continue;
                }
            }

            //ステージが予定数より少なければ念のためにそれより1つ少ない数を生成
            int stageCount = Mathf.Min(_standByStage.Count - 1, _stageMaximumNumber);
            for (int i = 0; i < stageCount; i++)
            {
                StageSet(0);
            }
        }

        /// <summary>
        /// 地面や背景を動かす
        /// </summary>
        /// <param name="speed">速度の倍率</param>
        public void UpdateStage(float speed)
        {
            if (!_backGroundController)
            {
                return;
            }

            //移動量
            float moveSpeed = (_initialMoveSpeed * speed) * Time.deltaTime;

            //背景を動かす
            _backGroundController.ChangeValue(moveSpeed);

            //スタート時のステージが描画されていれば動かす
            if (_startStage.gameObject.activeSelf)
            {
                _startStage.transform.Translate(Vector3.left * moveSpeed);
            }

            //ステージを動かす
            for (int i = 0; i < _usingStage.Count; i++)
            {
                //描画されていなければ List から抜き、新たに設置する
                if (!_usingStage[i].gameObject.activeSelf)
                {
                    StageSet(Random.Range(0, _standByStage.Count));
                    //ステージを待機listに移動
                    _standByStage.Add(_usingStage[i]);
                    _usingStage.RemoveAt(i);
                    continue;
                }
                //動かす
                _usingStage[i].transform.Translate(Vector3.left * moveSpeed);
            }

        }

        /// <summary>
        /// ステージの入れ替え
        /// </summary>
        private void StageSet(int num)
        {
            _standByStage[num].transform.position = _usingStage.Count > 0 ? _usingStage[_usingStage.Count - 1].Position() : _startStage.Position();
            _standByStage[num].ActiveChanger(true);
            _usingStage.Add(_standByStage[num]);
            _standByStage.Remove(_standByStage[num]);
        }

    }
}