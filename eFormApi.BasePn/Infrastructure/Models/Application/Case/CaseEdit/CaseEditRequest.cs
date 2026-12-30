// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eFormApi.BasePn.Infrastructure.Models.Application.Case.CaseEdit;

using System.Collections.Generic;

public class CaseEditRequest
{
    public int Id { get; set; }

    public string Status { get; set; }

    public List<CaseEditRequestField> Fields { get; set; }

    public List<CaseEditRequestGroupField> GroupFields { get; set; }

    public List<CaseEditRequest> ElementList { get; set; }
}