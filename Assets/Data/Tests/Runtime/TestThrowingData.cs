using System;
using UnityEngine;

namespace AngryKoala.Data.Tests
{
    [DataFile(DataPersistence.Saved)]
    public sealed class TestThrowingData : DataContainer
    {
        [SerializeField] private int _score;
        public int Score
        {
            get => _score;
            set => _score = value;
        }

        [SerializeField] private bool _allowMigration;
        public bool AllowMigration
        {
            get => _allowMigration;
            set => _allowMigration = value;
        }

        public int MigrationCount { get; private set; }

        protected override int Version => 2;

        protected override void Migrate(int savedVersion, string savedJson)
        {
            MigrationCount++;
            _score++;

            if (!_allowMigration)
            {
                throw new InvalidOperationException("Migrate failed on purpose.");
            }
        }
    }
}
