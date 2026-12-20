using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Unity.Profiling;
using UnityEngine;

namespace ProjetComparaison
{
    public sealed class CameraPathReplayer : MonoBehaviour
    {
        [Serializable]
        private struct PointCle
        {
            public float temps;
            public Vector3 position;
            public Quaternion rotation;
        }

        [Header("Fichier du chemin (relatif à la racine du dépôt)")]
        [SerializeField] private string cheminRelatif = "../chemin_camera.txt";

        [Header("Paramètres de lecture")]
        [SerializeField] private bool lancerAuDemarrage = true;
        [SerializeField] private bool boucler = false;
        [SerializeField] private bool interpolationCubique = true;
        [SerializeField] private bool convertirDepuisMainDroiteOpenGL = true;

        [Header("Mesures automatiques (S2 / S4)")]
        [SerializeField] private bool enregistrerMesuresCsv = true;
        [SerializeField] private string dossierSortieMesures = "../";

        private readonly List<PointCle> _points = new List<PointCle>(64);
        private readonly List<float> _tempsFramesMs = new List<float>(4096);
        private readonly List<long> _drawCallsFrames = new List<long>(4096);

        private ProfilerRecorder _drawCallsRecorder;
        private ProfilerRecorder _mainThreadTimeRecorder;

        private float _tempsEcoule;
        private int _indexCourant;
        private bool _enLecture;
        private float _tempsChargementMs;

        private void OnEnable()
        {
            _drawCallsRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
            _mainThreadTimeRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread", 1);
        }

        private void OnDisable()
        {
            if (_drawCallsRecorder.Valid) _drawCallsRecorder.Dispose();
            if (_mainThreadTimeRecorder.Valid) _mainThreadTimeRecorder.Dispose();
        }

        private void Start()
        {
            float debutChargement = Time.realtimeSinceStartup;
            ChargerChemin();
            _tempsChargementMs = (Time.realtimeSinceStartup - debutChargement) * 1000f;

            if (lancerAuDemarrage && _points.Count >= 2)
            {
                DemarrerLecture();
            }
        }

        public void DemarrerLecture()
        {
            if (_points.Count < 2)
            {
                Debug.LogWarning("[CameraPathReplayer] Au moins 2 points clés sont requis.");
                return;
            }

            _tempsEcoule = _points[0].temps;
            _indexCourant = 0;
            _tempsFramesMs.Clear();
            _drawCallsFrames.Clear();
            _enLecture = true;

            AppliquerTransform(0, 1, 0f);
        }

        private void Update()
        {
            if (!_enLecture || _points.Count < 2) return;

            // Enregistrement des métriques sans allocation (List pré-allouée)
            float frameMs = _mainThreadTimeRecorder.Valid && _mainThreadTimeRecorder.LastValue > 0
                ? _mainThreadTimeRecorder.LastValue * 1e-6f
                : Time.unscaledDeltaTime * 1000f;

            _tempsFramesMs.Add(frameMs);
            _drawCallsFrames.Add(_drawCallsRecorder.Valid ? _drawCallsRecorder.LastValue : 0);

            _tempsEcoule += Time.deltaTime;
            float tempsFin = _points[_points.Count - 1].temps;

            if (_tempsEcoule >= tempsFin)
            {
                AppliquerTransform(_points.Count - 2, _points.Count - 1, 1f);

                if (boucler)
                {
                    _tempsEcoule = _points[0].temps;
                    _indexCourant = 0;
                }
                else
                {
                    _enLecture = false;
                    ExporterResumeMesures();
                }
                return;
            }

            while (_indexCourant < _points.Count - 2 && _tempsEcoule > _points[_indexCourant + 1].temps)
            {
                _indexCourant++;
            }

            PointCle p1 = _points[_indexCourant];
            PointCle p2 = _points[_indexCourant + 1];
            float dureeSegment = Mathf.Max(0.0001f, p2.temps - p1.temps);
            float t = Mathf.Clamp01((_tempsEcoule - p1.temps) / dureeSegment);

            AppliquerTransform(_indexCourant, _indexCourant + 1, t);
        }

        private void AppliquerTransform(int idx1, int idx2, float t)
        {
            PointCle p1 = _points[idx1];
            PointCle p2 = _points[idx2];

            Vector3 pos;
            if (interpolationCubique && _points.Count >= 4)
            {
                PointCle p0 = _points[Mathf.Max(0, idx1 - 1)];
                PointCle p3 = _points[Mathf.Min(_points.Count - 1, idx2 + 1)];
                pos = CatmullRom(p0.position, p1.position, p2.position, p3.position, t);
            }
            else
            {
                pos = Vector3.Lerp(p1.position, p2.position, t);
            }

            // Slerp garantit une vitesse angulaire constante et fluide
            Quaternion rot = Quaternion.Slerp(p1.rotation, p2.rotation, t);
            transform.SetPositionAndRotation(pos, rot);
        }

        private static Vector3 CatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
        {
            float t2 = t * t;
            float t3 = t2 * t;
            return 0.5f * (
                (2f * p1) +
                (-p0 + p2) * t +
                (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 +
                (-p0 + 3f * p1 - 3f * p2 + p3) * t3
            );
        }

        private void ChargerChemin()
        {
            _points.Clear();
            string cheminComplet = Path.GetFullPath(Path.Combine(Application.dataPath, cheminRelatif));

            if (!File.Exists(cheminComplet))
            {
                Debug.LogError($"[CameraPathReplayer] Fichier introuvable : {cheminComplet}");
                return;
            }

            string[] lignes = File.ReadAllLines(cheminComplet);
            char[] separateurs = { ' ', '\t', ';', ',' };

            for (int i = 0; i < lignes.Length; i++)
            {
                string ligne = lignes[i].Trim();
                if (string.IsNullOrEmpty(ligne) || ligne.StartsWith("#")) continue;

                string[] cols = ligne.Split(separateurs, StringSplitOptions.RemoveEmptyEntries);
                if (cols.Length < 6) continue;

                if (float.TryParse(cols[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float temps) &&
                    float.TryParse(cols[1], NumberStyles.Float, CultureInfo.InvariantCulture, out float x) &&
                    float.TryParse(cols[2], NumberStyles.Float, CultureInfo.InvariantCulture, out float y) &&
                    float.TryParse(cols[3], NumberStyles.Float, CultureInfo.InvariantCulture, out float z) &&
                    float.TryParse(cols[4], NumberStyles.Float, CultureInfo.InvariantCulture, out float yaw) &&
                    float.TryParse(cols[5], NumberStyles.Float, CultureInfo.InvariantCulture, out float pitch))
                {
                    Vector3 pos = convertirDepuisMainDroiteOpenGL ? new Vector3(x, y, -z) : new Vector3(x, y, z);
                    Quaternion rot = convertirDepuisMainDroiteOpenGL
                        ? Quaternion.Euler(-pitch, -yaw, 0f)
                        : Quaternion.Euler(pitch, yaw, 0f);

                    _points.Add(new PointCle
                    {
                        temps = temps,
                        position = pos,
                        rotation = rot
                    });
                }
            }

            _points.Sort((a, b) => a.temps.CompareTo(b.temps));
            Debug.Log($"[CameraPathReplayer] {_points.Count} points chargés en {_tempsChargementMs:F2} ms.");
        }

        private void ExporterResumeMesures()
        {
            if (_tempsFramesMs.Count == 0) return;

            float sommeMs = 0f;
            float minMs = float.MaxValue;
            float maxMs = 0f;
            long sommeDrawCalls = 0;

            for (int i = 0; i < _tempsFramesMs.Count; i++)
            {
                float ms = _tempsFramesMs[i];
                sommeMs += ms;
                if (ms < minMs) minMs = ms;
                if (ms > maxMs) maxMs = ms;
                sommeDrawCalls += _drawCallsFrames[i];
            }

            float moyenneMs = sommeMs / _tempsFramesMs.Count;
            float moyenneDrawCalls = (float)sommeDrawCalls / _tempsFramesMs.Count;
            float memoireTotaleMo = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / (1024f * 1024f);

            Debug.Log(
                $"[MESURES UNITY S2] Frames: {_tempsFramesMs.Count} | " +
                $"Temps image moyen: {moyenneMs:F2} ms (min {minMs:F2}, max {maxMs:F2}) | " +
                $"Draw Calls moyens: {moyenneDrawCalls:F1} | " +
                $"Mémoire allouée: {memoireTotaleMo:F1} Mo | " +
                $"Chargement chemin: {_tempsChargementMs:F2} ms"
            );

            if (!enregistrerMesuresCsv) return;

            string dossier = Path.GetFullPath(Path.Combine(Application.dataPath, dossierSortieMesures));
            Directory.CreateDirectory(dossier);
            string fichierCsv = Path.Combine(dossier, "mesures_unity_s2.csv");

            var sb = new StringBuilder(_tempsFramesMs.Count * 24);
            sb.AppendLine("frame;temps_cpu_ms;draw_calls");
            for (int i = 0; i < _tempsFramesMs.Count; i++)
            {
                sb.Append(i).Append(';')
                  .Append(_tempsFramesMs[i].ToString("F3", CultureInfo.InvariantCulture)).Append(';')
                  .Append(_drawCallsFrames[i]).AppendLine();
            }

            File.WriteAllText(fichierCsv, sb.ToString(), Encoding.UTF8);
            Debug.Log($"[MESURES UNITY S2] Relevé CSV écrit dans : {fichierCsv}");
        }
    }
}