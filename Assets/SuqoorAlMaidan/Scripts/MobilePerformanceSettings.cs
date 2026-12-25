using UnityEngine;

namespace SuqoorAlMaidan
{
    public class MobilePerformanceSettings : MonoBehaviour
    {
        public enum QualityPreset { Low, Medium, High }
        public QualityPreset defaultPreset = QualityPreset.Medium;
        public bool autoDetect = true;

        private void Awake()
        {
            QualityPreset preset = autoDetect ? DetectPreset() : defaultPreset;
            ApplyPreset(preset);
        }

        private QualityPreset DetectPreset()
        {
            int memory = SystemInfo.systemMemorySize;
            int graphics = SystemInfo.graphicsMemorySize;
            if (memory <= 3000 || graphics <= 512) return QualityPreset.Low;
            if (memory <= 6000 || graphics <= 1500) return QualityPreset.Medium;
            return QualityPreset.High;
        }

        public void SetLow() => ApplyPreset(QualityPreset.Low);
        public void SetMedium() => ApplyPreset(QualityPreset.Medium);
        public void SetHigh() => ApplyPreset(QualityPreset.High);

        public void ApplyPreset(QualityPreset preset)
        {
            QualitySettings.vSyncCount = 0;
            int target = preset == QualityPreset.Low ? 30 : 60;
            Application.targetFrameRate = target;
            float scale = preset == QualityPreset.Low ? 0.75f : (preset == QualityPreset.Medium ? 0.9f : 1f);
            ScalableBufferManager.ResizeBuffers(scale, scale);
            QualitySettings.shadowDistance = preset == QualityPreset.Low ? 20f : (preset == QualityPreset.Medium ? 35f : 55f);
            QualitySettings.shadowCascades = preset == QualityPreset.Low ? 1 : 2;
            QualitySettings.shadowResolution = preset == QualityPreset.Low ? ShadowResolution.Low : ShadowResolution.Medium;
            QualitySettings.lodBias = preset == QualityPreset.Low ? 0.7f : (preset == QualityPreset.Medium ? 1f : 1.35f);
            QualitySettings.pixelLightCount = preset == QualityPreset.Low ? 1 : (preset == QualityPreset.Medium ? 2 : 4);
            QualitySettings.realtimeReflectionProbes = preset == QualityPreset.High;
            QualitySettings.anisotropicFiltering = preset == QualityPreset.Low ? AnisotropicFiltering.Disable : AnisotropicFiltering.PerTextureLimit;
        }
    }
}
