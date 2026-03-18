using UnityEngine;
using UnityEngine.Rendering;

namespace Project404.Runtime.Core
{
    public class GlitchDirector : MonoBehaviour
    {
        [SerializeField] private MentalStateSystem mentalStateSystem;
        [SerializeField] private Volume glitchVolume;
        [SerializeField] private Camera targetCamera;
        [SerializeField] private float minFieldOfView = 55f;
        [SerializeField] private float maxFieldOfView = 68f;
        [SerializeField] private float swayAmplitude = 0.15f;

        private Vector3 defaultLocalRotation;

        private void Awake()
        {
            if (targetCamera != null)
            {
                defaultLocalRotation = targetCamera.transform.localEulerAngles;
            }
        }

        private void Update()
        {
            if (mentalStateSystem == null)
            {
                return;
            }

            var stress = mentalStateSystem.GetStress01();
            if (glitchVolume != null)
            {
                glitchVolume.weight = stress;
            }

            if (targetCamera != null)
            {
                targetCamera.fieldOfView = Mathf.Lerp(maxFieldOfView, minFieldOfView, stress);
                var sway = Mathf.Sin(Time.time * 1.7f) * stress * swayAmplitude;
                targetCamera.transform.localRotation = Quaternion.Euler(defaultLocalRotation + new Vector3(0f, 0f, sway));
            }
        }

        public void Bind(MentalStateSystem targetMentalStateSystem, Camera cameraOverride = null)
        {
            mentalStateSystem = targetMentalStateSystem;
            if (cameraOverride != null)
            {
                targetCamera = cameraOverride;
                defaultLocalRotation = targetCamera.transform.localEulerAngles;
            }
        }
    }
}
