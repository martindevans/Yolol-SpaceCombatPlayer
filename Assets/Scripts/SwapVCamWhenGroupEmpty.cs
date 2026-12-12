
using UnityEngine;

namespace Assets.Scripts
{
    public class SwapVCamWhenGroupEmpty
        : MonoBehaviour
    {
        private Unity.Cinemachine.ICinemachineTargetGroup _group;

        public Unity.Cinemachine.CinemachineVirtualCamera Empty;
        public Unity.Cinemachine.CinemachineVirtualCamera NotEmpty;

        public int ActivePriority;
        public int InactivePriority;

        private void OnEnable()
        {
            _group = GetComponent<Unity.Cinemachine.ICinemachineTargetGroup>();
        }

        // Update is called once per frame
        private void Update()
        {
            if (_group.IsEmpty)
            {
                Empty.Priority = ActivePriority;
                NotEmpty.Priority = InactivePriority;
            }
            else
            {
                Empty.Priority = InactivePriority;
                NotEmpty.Priority = ActivePriority;
            }
        }
    }
}
