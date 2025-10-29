using Boundle.Core.Mods;
using System;
using UnityEngine;
using R3;

namespace Boundle.Network
{
    [RequireComponent(typeof(ModsLoader))]
    public abstract class ModsSynchronizer : MonoBehaviour
    {
        private readonly Subject<string> onOploadedSubject = new Subject<string>();
        public Observable<string> OnOploaded => onOploadedSubject;
        private readonly Subject<string> onDownloadedSubject = new Subject<string>();
        public Observable<string> OnDownloaded => onDownloadedSubject;
        protected ModsLoader mLoader => GetComponent<ModsLoader>();

        public abstract void Upload(string modPath);
        public abstract void Download(string modUrl, string outputPath);

        protected void UploadEvent(string url) => onOploadedSubject.OnNext();
        protected void DownloadEvent(string url) => onDownloadedSubject.OnNext();
        private void OnDestroy()
        {
            onOploadedSubject.Dispose();
            onDownloadedSubject.Dispose();
        }
    }
}
