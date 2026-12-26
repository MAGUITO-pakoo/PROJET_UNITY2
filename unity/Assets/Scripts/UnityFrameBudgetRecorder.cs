using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;

namespace ProjetComparaison
{
    public sealed class UnityFrameBudgetRecorder : MonoBehaviour
    {
        [Header("Sortie CSV (relatif à Assets/)")]
        [SerializeField] private string dossierSortie = "../../";
        [SerializeField] private string nomFichier = "budget_unity_s4.csv";
        [SerializeField] private bool desactiverVsyncPourMesure = true;

        private struct EchantillonFrame
        {
            public int frame;
            public float totalMs;
            public float mainThreadMs;
            public float renderThreadMs;
            public long gcAllocBytes;
            public long drawCalls;
            public long setPassCalls;
        }

        private readonly List<EchantillonFrame> _echantillons = new List<EchantillonFrame>(4096);

        private ProfilerRecorder _mainThreadRecorder;
        private ProfilerRecorder _renderThreadRecorder;
        private ProfilerRecorder _gcAllocRecorder;
        private ProfilerRecorder _drawCallsRecorder;
        private ProfilerRecorder _setPassRecorder;

        private bool _enCours;
        private int _indexFrame;
        private int _vsyncPrecedent;

        private void OnEnable()
        {
            if (desactiverVsyncPourMesure)
            {
                _vsyncPrecedent = QualitySettings.vSyncCount;
                QualitySettings.vSyncCount = 0;
            }

            _mainThreadRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 1);
            _renderThreadRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Render Thread", 1);
            _gcAllocRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame", 1);
            _drawCallsRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count", 1);
            _setPassRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count", 1);
        }

        private void OnDisable()
        {
            if (_enCours)
            {
                ArreterEtExporter();
            }

            DisposeRecorder(ref _mainThreadRecorder);
            DisposeRecorder(ref _renderThreadRecorder);
            DisposeRecorder(ref _gcAllocRecorder);
            DisposeRecorder(ref _drawCallsRecorder);
            DisposeRecorder(ref _setPassRecorder);

            if (desactiverVsyncPourMesure)
            {
                QualitySettings.vSyncCount = _vsyncPrecedent;
            }
        }

        public void DemarrerReleve()
        {
            _echantillons.Clear();
            _indexFrame = 0;
            _enCours = true;
        }

        public void ArreterEtExporter()
        {
            if (!_enCours) return;
            _enCours = false;

            if (_echantillons.Count == 0) return;

            double sommeTotal = 0.0;
            double sommeMain = 0.0;
            double sommeRender = 0.0;
            long sommeGc = 0;
            long sommeDraw = 0;
            long sommeSetPass = 0;
            long maxGcFrame = 0;

            for (int i = 0; i < _echantillons.Count; i++)
            {
                EchantillonFrame e = _echantillons[i];
                sommeTotal += e.totalMs;
                sommeMain += e.mainThreadMs;
                sommeRender += e.renderThreadMs;
                sommeGc += e.gcAllocBytes;
                sommeDraw += e.drawCalls;
                sommeSetPass += e.setPassCalls;
                if (e.gcAllocBytes > maxGcFrame) maxGcFrame = e.gcAllocBytes;
            }

            int n = _echantillons.Count;
            double moyTotal = sommeTotal / n;
            double moyMain = sommeMain / n;
            double moyRender = sommeRender / n;
            double moyDraw = (double)sommeDraw / n;
            double moySetPass = (double)sommeSetPass / n;
            float memoireMo = Profiler.GetTotalAllocatedMemoryLong() / (1024f * 1024f);

            Debug.Log(
                $"[BUDGET UNITY S4] frames={n} | total={moyTotal:F2} ms | main={moyMain:F2} ms | " +
                $"render={moyRender:F2} ms | draw={moyDraw:F1} | setpass={moySetPass:F1} | " +
                $"gc_total={sommeGc} B (max/frame={maxGcFrame} B) | mem={memoireMo:F1} Mo"
            );

            string dossier = Path.GetFullPath(Path.Combine(Application.dataPath, dossierSortie));
            Directory.CreateDirectory(dossier);
            string cheminCsv = Path.Combine(dossier, nomFichier);

            var sb = new StringBuilder(n * 64);
            sb.AppendLine("frame;total_ms;main_thread_ms;render_thread_ms;gc_alloc_bytes;draw_calls;setpass_calls");

            for (int i = 0; i < n; i++)
            {
                EchantillonFrame e = _echantillons[i];
                sb.Append(e.frame).Append(';')
                  .Append(e.totalMs.ToString("F3", CultureInfo.InvariantCulture)).Append(';')
                  .Append(e.mainThreadMs.ToString("F3", CultureInfo.InvariantCulture)).Append(';')
                  .Append(e.renderThreadMs.ToString("F3", CultureInfo.InvariantCulture)).Append(';')
                  .Append(e.gcAllocBytes).Append(';')
                  .Append(e.drawCalls).Append(';')
                  .Append(e.setPassCalls).AppendLine();
            }

            File.WriteAllText(cheminCsv, sb.ToString(), Encoding.UTF8);
            Debug.Log($"[BUDGET UNITY S4] CSV écrit : {cheminCsv}");
        }

        private void LateUpdate()
        {
            if (!_enCours) return;

            float totalMs = Time.unscaledDeltaTime * 1000f;
            float mainMs = _mainThreadRecorder.Valid && _mainThreadRecorder.LastValue > 0
                ? _mainThreadRecorder.LastValue * 1e-6f
                : totalMs;
            float renderMs = _renderThreadRecorder.Valid && _renderThreadRecorder.LastValue > 0
                ? _renderThreadRecorder.LastValue * 1e-6f
                : 0f;

            long gcBytes = _gcAllocRecorder.Valid ? _gcAllocRecorder.LastValue : 0L;
            long drawCalls = _drawCallsRecorder.Valid ? _drawCallsRecorder.LastValue : 0L;
            long setPass = _setPassRecorder.Valid ? _setPassRecorder.LastValue : 0L;

            _echantillons.Add(new EchantillonFrame
            {
                frame = _indexFrame++,
                totalMs = totalMs,
                mainThreadMs = mainMs,
                renderThreadMs = renderMs,
                gcAllocBytes = gcBytes,
                drawCalls = drawCalls,
                setPassCalls = setPass
            });
        }

        private static void DisposeRecorder(ref ProfilerRecorder recorder)
        {
            if (recorder.Valid)
            {
                recorder.Dispose();
            }
        }
    }
}