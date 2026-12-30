// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eFormApi.BasePn.Infrastructure.Models.Application.Case.CaseEdit;

using System.Collections.Generic;

public class CaseEditRequestGroupField
{
    public int Id { get; set; }

    public string Label { get; set; }

    public string Description { get; set; }

    public string Color { get; set; }

    public int DisplayOrder { get; set; }

    public List<CaseEditRequestField> Fields { get; set; }
}