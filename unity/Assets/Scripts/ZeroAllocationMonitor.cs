using Unity.Profiling;
using UnityEngine;

namespace ProjetComparaison
{
    public sealed class ZeroAllocationMonitor : MonoBehaviour
    {
        [SerializeField] private float intervalleSecondes = 1f;

        private ProfilerRecorder allocationGcRecorder;
        private float tempsDepuisEchantillon;
        private long allocationDebut;
        private long allocationActuelle;
        private long allocationMaximum;
        private bool mesureActive;

        public long AllocationActuelleOctets => allocationActuelle;
        public long AllocationMaximumOctets => allocationMaximum;

        private void OnEnable()
        {
            allocationGcRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Reserved");
            allocationDebut = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();
            allocationActuelle = allocationDebut;
            allocationMaximum = allocationDebut;
            tempsDepuisEchantillon = 0f;
            mesureActive = true;
        }

        private void OnDisable()
        {
            mesureActive = false;
            if (allocationGcRecorder.Valid)
                allocationGcRecorder.Dispose();
        }

        private void Update()
        {
            if (!mesureActive)
                return;

            allocationActuelle = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong();
            if (allocationActuelle > allocationMaximum)
                allocationMaximum = allocationActuelle;

            tempsDepuisEchantillon += Time.unscaledDeltaTime;
            if (tempsDepuisEchantillon < intervalleSecondes)
                return;

            tempsDepuisEchantillon = 0f;
            long ecart = allocationActuelle - allocationDebut;
            Debug.Log(
                $"[GC UNITY] Allouée={allocationActuelle / 1048576f:F2} Mo | " +
                $"Écart depuis le début={ecart / 1048576f:F2} Mo | " +
                $"GC réservé={allocationGcRecorder.LastValue / 1048576f:F2} Mo"
            );
        }

        [ContextMenu("Afficher le résultat")]
        public void AfficherResultat()
        {
            long delta = allocationMaximum - allocationDebut;
            Debug.Log($"[GC UNITY] Pic d'allocation pendant le jeu: {delta} octets");
        }
    }
}
