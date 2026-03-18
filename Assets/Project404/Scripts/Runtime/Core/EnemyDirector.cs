using System.Collections.Generic;
using Project404.Runtime.Gameplay;
using UnityEngine;

namespace Project404.Runtime.Core
{
    public class EnemyDirector : MonoBehaviour
    {
        private readonly List<CompilerFragmentAgent> agents = new List<CompilerFragmentAgent>();

        public void Register(CompilerFragmentAgent agent)
        {
            if (agent != null && !agents.Contains(agent))
            {
                agents.Add(agent);
            }
        }

        public void Unregister(CompilerFragmentAgent agent)
        {
            agents.Remove(agent);
        }

        public void BroadcastPlayerSeen(Transform player)
        {
            foreach (var agent in agents)
            {
                if (agent != null)
                {
                    agent.SetChaseTarget(player);
                }
            }
        }

        public void StandDownAll()
        {
            foreach (var agent in agents)
            {
                if (agent != null)
                {
                    agent.ClearTarget();
                }
            }
        }
    }
}
