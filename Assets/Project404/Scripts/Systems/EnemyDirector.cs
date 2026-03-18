using System;
using System.Collections.Generic;
using UnityEngine;
using Project404.Data;

namespace Project404.Systems
{
    public interface IEnemyAgent
    {
        string EnemyId { get; }
        void SetAlertState(EnemyAlertState alertState);
        void SetPlayerTarget(Transform target);
    }

    public sealed class EnemyDirector : MonoBehaviour
    {
        private readonly Dictionary<string, EncounterDefinition> encounterDefinitions = new Dictionary<string, EncounterDefinition>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, IEnemyAgent> registeredEnemies = new Dictionary<string, IEnemyAgent>(StringComparer.OrdinalIgnoreCase);

        public string CurrentEncounterId { get; private set; } = string.Empty;
        public EnemyAlertState CurrentAlertState { get; private set; } = EnemyAlertState.Dormant;
        public Transform CurrentTarget { get; private set; }
        public event Action<EnemyAlertState> AlertStateChanged;

        public void RegisterEncounterDefinitions(IEnumerable<EncounterDefinition> encounters)
        {
            if (encounters == null)
            {
                return;
            }

            foreach (var encounter in encounters)
            {
                if (encounter == null)
                {
                    continue;
                }

                encounterDefinitions[encounter.Id] = encounter;
            }
        }

        public bool TryActivateEncounter(string encounterId)
        {
            if (string.IsNullOrWhiteSpace(encounterId))
            {
                return false;
            }

            if (!encounterDefinitions.TryGetValue(encounterId, out var encounter) || encounter == null)
            {
                return false;
            }

            CurrentEncounterId = encounter.Id;
            SetGlobalAlert(encounter.startingAlertState);
            return true;
        }

        public void RegisterEnemy(IEnemyAgent agent)
        {
            if (agent == null || string.IsNullOrWhiteSpace(agent.EnemyId))
            {
                return;
            }

            registeredEnemies[agent.EnemyId] = agent;
        }

        public void UnregisterEnemy(string enemyId)
        {
            if (string.IsNullOrWhiteSpace(enemyId))
            {
                return;
            }

            registeredEnemies.Remove(enemyId);
        }

        public void RegisterEncounter(EncounterDefinition encounter)
        {
            if (encounter == null)
            {
                return;
            }

            encounterDefinitions[encounter.Id] = encounter;
        }

        public void SetGlobalAlert(EnemyAlertState alertState, Transform target = null)
        {
            CurrentAlertState = alertState;
            CurrentTarget = target;

            foreach (var agent in registeredEnemies.Values)
            {
                agent.SetAlertState(alertState);
                agent.SetPlayerTarget(target);
            }

            AlertStateChanged?.Invoke(CurrentAlertState);
        }

        public void SetCurrentTarget(Transform target)
        {
            CurrentTarget = target;

            foreach (var agent in registeredEnemies.Values)
            {
                agent.SetPlayerTarget(target);
            }
        }

        public void ClearEncounter()
        {
            CurrentEncounterId = string.Empty;
            SetGlobalAlert(EnemyAlertState.Dormant, null);
        }
    }
}
