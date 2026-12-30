// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eFormApi.BasePn.Infrastructure.Models.Application.Case.CaseEdit;

using System.Collections.Generic;

public class CaseEditRequestField
{
    public string FieldType { get; set; }

    public List<CaseEditRequestFieldValue> FieldValues { get; set; }
}