using System;
using UnityEngine;

namespace Project404.Runtime.Data
{
    public abstract class Project404Definition : ScriptableObject
    {
        [SerializeField] private string definitionId;

        public string DefinitionId => definitionId;

        protected virtual void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(definitionId))
            {
                definitionId = Guid.NewGuid().ToString("N");
            }
        }
    }
}
