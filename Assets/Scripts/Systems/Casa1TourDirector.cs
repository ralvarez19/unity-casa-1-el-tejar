using System;
using UnityEngine;

namespace Casa1
{
    /// <summary>
    /// Orquesta el Tour guiado automático por los espacios principales de Casa 1.
    /// </summary>
    public class Casa1TourDirector : MonoBehaviour
    {
        public bool IsActive { get; private set; }
        public bool IsPaused { get; private set; }
        public bool IsCompleted { get; private set; }
        public int CurrentStepIndex { get; private set; }

        public event Action<TourStopData, int> OnStepChanged;
        public event Action OnTourCompleted;
        public event Action OnTourStopped;

        float _stepElapsed;

        public void StartTour()
        {
            IsActive = true;
            IsPaused = false;
            IsCompleted = false;
            CurrentStepIndex = 0;
            _stepElapsed = 0f;
            OnStepChanged?.Invoke(Casa1Config.TourStops[0], 0);
        }

        public void TogglePause()
        {
            if (!IsActive) return;
            IsPaused = !IsPaused;
        }

        public void PauseFromUserTakeover()
        {
            if (IsActive && !IsPaused)
            {
                IsPaused = true;
            }
        }

        public void StopTour()
        {
            IsActive = false;
            IsPaused = false;
            IsCompleted = false;
            OnTourStopped?.Invoke();
        }

        void Update()
        {
            if (!IsActive || IsPaused) return;
            var stops = Casa1Config.TourStops;
            if (CurrentStepIndex < 0 || CurrentStepIndex >= stops.Length) return;

            _stepElapsed += Time.unscaledDeltaTime;
            if (_stepElapsed >= stops[CurrentStepIndex].durationSec)
            {
                _stepElapsed = 0f;
                CurrentStepIndex++;
                if (CurrentStepIndex >= stops.Length)
                {
                    IsActive = false;
                    IsPaused = false;
                    IsCompleted = true;
                    OnTourCompleted?.Invoke();
                }
                else
                {
                    OnStepChanged?.Invoke(stops[CurrentStepIndex], CurrentStepIndex);
                }
            }
        }
    }
}
