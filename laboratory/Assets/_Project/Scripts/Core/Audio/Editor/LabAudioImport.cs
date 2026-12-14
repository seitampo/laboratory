using UnityEditor;
using UnityEngine;

namespace Lab.EditorTools
{
    // Long ambient loops stream from disk; short effects stay decompressed for instant playback.
    sealed class LabAudioImport : AssetPostprocessor
    {
        void OnPreprocessAudio()
        {
            if(!assetPath.Contains("/Resources/Audio/"))return;
            var importer=(AudioImporter)assetImporter;
            var settings=importer.defaultSampleSettings;
            bool ambient=assetPath.Contains("/Audio/Ambient/");
            settings.loadType=ambient?AudioClipLoadType.Streaming:AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat=AudioCompressionFormat.Vorbis;
            settings.quality=ambient?.6f:.75f;
            importer.defaultSampleSettings=settings;
            importer.forceToMono=!ambient;
            importer.loadInBackground=ambient;
        }
    }
}
