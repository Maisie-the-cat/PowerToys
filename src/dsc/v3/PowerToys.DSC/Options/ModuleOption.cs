// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.CommandLine;
using System.CommandLine.Parsing;
using ManagedCommon;

namespace PowerToys.DSC.Options;

internal sealed class ModuleOption : Option<string>
{
    public ModuleOption()
        : base("--module", "The module name")
    {
        IsRequired = true;
        AddValidator(OptionValidator);
    }

    private void OptionValidator(OptionResult result)
    {
        var value = result.GetValueOrDefault<string>() ?? string.Empty;
        if (!Enum.TryParse<ModuleType>(value, ignoreCase: true, out _))
        {
            result.ErrorMessage = $"Invalid module name. Valid values are: {string.Join(", ", Enum.GetValues<ModuleType>())}";
        }
    }
}
