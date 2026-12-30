using System;
using Zenject;
using UnityEngine;
using System.Threading;
using Cysharp.Threading.Tasks;

using scrbyy.FpsTemplate.Characters.Stats;
using scrbyy.FpsTemplate.InputSystem.Interfaces;
using scrbyy.FpsTemplate.Characters.Player.Movement.Collisions;
using scrbyy.FpsTemplate.Characters.Player.Movement.Collisions.GroundChecker;


namespace scrbyy.FpsTemplate.Characters.Player.Movement.Abilities
{
    public class CharacterRun : MonoBehaviour
    {
        public event Action RunStarted;
        public event Action RunEnded;

        [SerializeField] private float _staminaCost;

        [Header("References")]
        [SerializeField] private CharacterEngine _characterEngine;
        [SerializeField] private CharacterStamina _characterStamina;

        [Inject] private IGroundChecker _groundCheck;
        [Inject] private IMovementInputProvider _inputProvider;
        [Inject] private CharacterCollisionHandler _characterCollisionHandler;

        private CancellationTokenSource _runCts;
        private bool _isRunning = false;

        private void TryRun()
        {
            if (!_groundCheck.IsGrounded) return;

            if (!_characterStamina.IsEnoughStamina(_staminaCost))
            {
                CancelRun();
                return;
            }

            if (!_characterEngine.IsMoving()) return;
            if (_isRunning) return;
            if (_characterCollisionHandler.IsCollisionedBySide()) return;

            _isRunning = true;

            _runCts?.Cancel();
            _runCts?.Dispose();
            _runCts = CancellationTokenSource.CreateLinkedTokenSource(this.GetCancellationTokenOnDestroy());

            ReduceStaminaAsync(_runCts.Token).Forget();

            RunStarted?.Invoke();
        }

        private void CancelRun()
        {
            if (!_isRunning) return;

            _isRunning = false;

            if (_runCts != null)
            {
                _runCts.Cancel();
                _runCts.Dispose();
                _runCts = null;
            }

            RunEnded?.Invoke();
        }

        private async UniTaskVoid ReduceStaminaAsync(CancellationToken cancellationToken)
        {
            while (_isRunning)
            {
                bool isCanceled = await UniTask.Yield(PlayerLoopTiming.FixedUpdate, cancellationToken).SuppressCancellationThrow();

                if (isCanceled) break;

                _characterStamina.Decrease(_staminaCost);

                if (_characterStamina.IsEnoughStamina(_staminaCost) == false || _characterEngine.IsMoving() == false)
                {
                    CancelRun();
                    break;
                }
            }
        }

        private void OnEnable()
        {
            _inputProvider.RunStarted += TryRun;
            _inputProvider.RunReleased += CancelRun;
        }

        private void OnDisable()
        {
            _inputProvider.RunReleased -= CancelRun;
            _inputProvider.RunStarted -= TryRun;

            CancelRun();
        }
    }
}