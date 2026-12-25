using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace Casa1
{
    /// <summary>
    /// Controlador de cámara dual para Casa 1:
    /// 1) Modo Órbita/Vistas con CinemachineCamera (amortiguación, zoom, paneo, límites exteriores y transiciones suaves).
    /// 2) Modo Recorrido a pie (1ª persona a 1.65 m) usando InputSystem.actions.
    /// </summary>
    public class Casa1CameraRig : MonoBehaviour
    {
        public CinemachineCamera virtualCamera;
        public Casa1ModelController modelController;
        public Casa1HudController hudController;

        public event Action OnUserTakeover;

        [Header("Modo de navegación")]
        public bool WalkMode { get; private set; }
        public Vector2 TouchMoveInput { get; set; }

        // Estado orbital
        Vector3 _targetPos = new Vector3(0f, 2.5f, 0f);
        float _yaw = -32f;
        float _pitch = 20f;
        float _distance = 22f;

        Vector3 _currentTarget;
        float _currentYaw;
        float _currentPitch;
        float _currentDistance;

        // Transición suave entre presets
        bool _isBlending;
        float _blendStartTime;
        float _blendDuration = 1.0f;
        Vector3 _blendFromPos;
        Vector3 _blendFromTarget;
        Vector3 _blendToPos;
        Vector3 _blendToTarget;

        // Modo caminar (1ª persona)
        Vector3 _walkPos = new Vector3(-2.0f, 1.85f, 6.0f);
        float _walkYaw;
        float _walkPitch = 2f;

        InputAction _moveAction;
        InputAction _lookAction;
        InputAction _clickAction;
        InputAction _rightClickAction;
        InputAction _scrollAction;
        InputAction _pointAction;
        InputAction _sprintAction;

        bool _dragging;
        bool _panning;

        void OnEnable()
        {
            var actions = InputSystem.actions;
            if (actions != null)
            {
                _moveAction = actions.FindAction("Player/Move", false);
                _lookAction = actions.FindAction("Player/Look", false);
                _sprintAction = actions.FindAction("Player/Sprint", false);
                _clickAction = actions.FindAction("UI/Click", false);
                _rightClickAction = actions.FindAction("UI/RightClick", false);
                _scrollAction = actions.FindAction("UI/ScrollWheel", false);
                _pointAction = actions.FindAction("UI/Point", false);

                _moveAction?.Enable();
                _lookAction?.Enable();
                _sprintAction?.Enable();
                _clickAction?.Enable();
                _rightClickAction?.Enable();
                _scrollAction?.Enable();
                _pointAction?.Enable();
            }
        }

        public void InitializeImmediate(CameraPresetId presetId)
        {
            WalkMode = false;
            _isBlending = false;
            if (TryGetPresetWorld(presetId, out var pos, out var target))
            {
                ApplyOrbitFromEndpoints(pos, target, immediate: true);
                var camTf = virtualCamera != null ? virtualCamera.transform : transform;
                camTf.position = pos;
                camTf.LookAt(target, Vector3.up);
            }
        }

        public void TransitionToPreset(CameraPresetId presetId, float durationSec = 1.05f)
        {
            if (WalkMode)
            {
                SetWalkMode(false);
            }
            if (!TryGetPresetWorld(presetId, out var pos, out var target)) return;

            var camTf = virtualCamera != null ? virtualCamera.transform : transform;
            _blendFromPos = camTf.position;
            _blendFromTarget = _currentTarget;
            _blendToPos = pos;
            _blendToTarget = target;
            _blendDuration = Mathf.Max(0.2f, durationSec);
            _blendStartTime = Time.unscaledTime;
            _isBlending = true;
        }

        public void SetWalkMode(bool enabled)
        {
            WalkMode = enabled;
            _isBlending = false;
            if (enabled)
            {
                // Posicionar al visitante frente al ingreso / sala a altura de ojos (1.65 m sobre contrapiso +0.20)
                Vector3 start = modelController != null
                    ? modelController.BlenderToWorld(new Vector3(3.6f, -2.5f, 1.85f))
                    : new Vector3(-2.6f, 1.85f, 8.0f);
                Vector3 lookAt = modelController != null
                    ? modelController.BlenderToWorld(new Vector3(4.5f, 2.5f, 1.65f))
                    : new Vector3(-1.7f, 1.65f, 3.0f);

                _walkPos = start;
                Vector3 dir = (lookAt - start).normalized;
                _walkYaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
                _walkPitch = -Mathf.Asin(Mathf.Clamp(dir.y, -0.8f, 0.8f)) * Mathf.Rad2Deg;
            }
            else
            {
                var camTf = virtualCamera != null ? virtualCamera.transform : transform;
                ApplyOrbitFromEndpoints(camTf.position, camTf.position + camTf.forward * 6f, immediate: true);
            }
        }

        public void StepWalkAltitude(float deltaMeters)
        {
            if (!WalkMode) return;
            _walkPos.y = Mathf.Clamp(_walkPos.y + deltaMeters, 1.45f, 7.8f);
        }

        bool TryGetPresetWorld(CameraPresetId id, out Vector3 worldPos, out Vector3 worldTarget)
        {
            foreach (var p in Casa1Config.Presets)
            {
                if (p.id == id)
                {
                    if (modelController != null)
                    {
                        worldPos = modelController.BlenderToWorld(p.blenderPosition);
                        worldTarget = modelController.BlenderToWorld(p.blenderTarget);
                    }
                    else
                    {
                        worldPos = Casa1Config.BlenderToUnity(p.blenderPosition.x, p.blenderPosition.y, p.blenderPosition.z);
                        worldTarget = Casa1Config.BlenderToUnity(p.blenderTarget.x, p.blenderTarget.y, p.blenderTarget.z);
                    }
                    return true;
                }
            }
            worldPos = new Vector3(12f, 6f, 14f);
            worldTarget = new Vector3(0f, 2.4f, 0f);
            return false;
        }

        void ApplyOrbitFromEndpoints(Vector3 camPos, Vector3 target, bool immediate)
        {
            Vector3 offset = camPos - target;
            float dist = Mathf.Clamp(offset.magnitude, 2.2f, 52f);
            Vector3 dir = offset / Mathf.Max(0.01f, offset.magnitude);
            float pitch = Mathf.Asin(Mathf.Clamp(dir.y, -0.95f, 0.95f)) * Mathf.Rad2Deg;
            float yaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;

            _targetPos = target;
            _distance = dist;
            _pitch = Mathf.Clamp(pitch, -20f, 82f);
            _yaw = yaw;

            if (immediate)
            {
                _currentTarget = _targetPos;
                _currentDistance = _distance;
                _currentPitch = _pitch;
                _currentYaw = _yaw;
            }
        }

        bool IsPointerOverUi()
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            {
                return true;
            }
            if (hudController != null && _pointAction != null)
            {
                Vector2 screenPos = _pointAction.ReadValue<Vector2>();
                if (hudController.IsPointerOverUi(screenPos))
                {
                    return true;
                }
            }
            return false;
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            var camTf = virtualCamera != null ? virtualCamera.transform : transform;

            bool overUi = IsPointerOverUi();
            bool leftDown = _clickAction != null && _clickAction.IsPressed();
            bool rightDown = _rightClickAction != null && _rightClickAction.IsPressed();

            if (!leftDown) _dragging = false;
            else if (!_dragging && !overUi)
            {
                _dragging = true;
                _isBlending = false;
                OnUserTakeover?.Invoke();
            }

            if (!rightDown) _panning = false;
            else if (!_panning && !overUi)
            {
                _panning = true;
                _isBlending = false;
                OnUserTakeover?.Invoke();
            }

            if (WalkMode)
            {
                UpdateWalkMode(camTf, dt, overUi);
                return;
            }

            if (_isBlending)
            {
                float t = Mathf.Clamp01((Time.unscaledTime - _blendStartTime) / _blendDuration);
                float ease = t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
                Vector3 pos = Vector3.Lerp(_blendFromPos, _blendToPos, ease);
                Vector3 tgt = Vector3.Lerp(_blendFromTarget, _blendToTarget, ease);
                camTf.position = pos;
                camTf.LookAt(tgt, Vector3.up);
                ApplyOrbitFromEndpoints(pos, tgt, immediate: true);
                if (t >= 1f) _isBlending = false;
                return;
            }

            Vector2 look = _lookAction != null ? _lookAction.ReadValue<Vector2>() : Vector2.zero;
            if (_dragging)
            {
                _yaw += look.x * 0.24f;
                _pitch = Mathf.Clamp(_pitch - look.y * 0.20f, -20f, 82f);
            }
            if (_panning)
            {
                Vector3 right = camTf.right;
                Vector3 up = camTf.up;
                float panSpeed = _distance * 0.0018f;
                _targetPos -= (right * look.x + up * look.y) * panSpeed;
                _targetPos.y = Mathf.Clamp(_targetPos.y, 0.2f, 9.5f);
            }

            if (!overUi && _scrollAction != null)
            {
                Vector2 scroll = _scrollAction.ReadValue<Vector2>();
                if (Mathf.Abs(scroll.y) > 0.01f)
                {
                    _distance = Mathf.Clamp(_distance - scroll.y * 0.02f * Mathf.Max(2f, _distance * 0.25f), 2.0f, 52f);
                    OnUserTakeover?.Invoke();
                }
            }

            // Permitir mover objetivo suavemente con WASD también en modo órbita
            Vector2 move = (_moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero) + TouchMoveInput;
            if (move.sqrMagnitude > 0.01f)
            {
                Vector3 fwd = Vector3.ProjectOnPlane(camTf.forward, Vector3.up).normalized;
                Vector3 rgt = Vector3.ProjectOnPlane(camTf.right, Vector3.up).normalized;
                _targetPos += (fwd * move.y + rgt * move.x) * (6.5f * dt);
                _isBlending = false;
            }

            float smooth = 1f - Mathf.Exp(-10f * dt);
            _currentYaw = Mathf.LerpAngle(_currentYaw, _yaw, smooth);
            _currentPitch = Mathf.Lerp(_currentPitch, _pitch, smooth);
            _currentDistance = Mathf.Lerp(_currentDistance, _distance, smooth);
            _currentTarget = Vector3.Lerp(_currentTarget, _targetPos, smooth);

            Quaternion rot = Quaternion.Euler(-_currentPitch, _currentYaw, 0f);
            Vector3 desiredPos = _currentTarget + rot * new Vector3(0f, 0f, _currentDistance);

            // Evitar bajar debajo del terreno
            float minY = Mathf.Sqrt(desiredPos.x * desiredPos.x + desiredPos.z * desiredPos.z) > 10f ? 0.85f : 0.38f;
            if (desiredPos.y < minY) desiredPos.y = minY;

            camTf.position = desiredPos;
            camTf.LookAt(_currentTarget, Vector3.up);
        }

        void UpdateWalkMode(Transform camTf, float dt, bool overUi)
        {
            Vector2 look = _lookAction != null ? _lookAction.ReadValue<Vector2>() : Vector2.zero;
            if (_dragging && !overUi)
            {
                _walkYaw += look.x * 0.22f;
                _walkPitch = Mathf.Clamp(_walkPitch - look.y * 0.18f, -65f, 65f);
            }

            Vector2 move = (_moveAction != null ? _moveAction.ReadValue<Vector2>() : Vector2.zero) + TouchMoveInput;
            float speed = (_sprintAction != null && _sprintAction.IsPressed()) ? 5.2f : 2.8f;

            Quaternion yawRot = Quaternion.Euler(0f, _walkYaw, 0f);
            Vector3 fwd = yawRot * Vector3.forward;
            Vector3 rgt = yawRot * Vector3.right;
            _walkPos += (fwd * move.y + rgt * move.x) * (speed * dt);
            _walkPos.x = Mathf.Clamp(_walkPos.x, -18f, 18f);
            _walkPos.z = Mathf.Clamp(_walkPos.z, -22f, 22f);

            camTf.position = Vector3.Lerp(camTf.position, _walkPos, 1f - Mathf.Exp(-14f * dt));
            camTf.rotation = Quaternion.Euler(_walkPitch, _walkYaw, 0f);
        }
    }
}
