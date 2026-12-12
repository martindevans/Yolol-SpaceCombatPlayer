
using UnityEngine;

namespace Assets.Scripts
{
    public class ImpulseTriggerOnEnable
        : MonoBehaviour
    {
        private Unity.Cinemachine.CinemachineImpulseSource _source;

        private void Awake()
        {
            _source = GetComponent<Unity.Cinemachine.CinemachineImpulseSource>();
        }

        private void OnEnable()
        {
            _source.GenerateImpulse();
        }
    }
}
