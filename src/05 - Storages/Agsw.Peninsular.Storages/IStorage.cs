/*
Copyright (C) Avant-Garde Software, S.L. - All Rights Reserved

Unauthorized copying of this file, via any medium is strictly prohibited
Proprietary and confidential
*/

using System;
using Agsw.Peninsular.Storages.Groups;

namespace Agsw.Peninsular.Storages
{
    public interface IStorage : IDisposable
    {
        IUpdGroupTimeOfDay GroupTimeOfDay { get; }
    }
}
