// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.

namespace Microting.eFormApi.BasePn.Infrastructure.Models.Application.Case.CaseEdit;

using System;
using System.Collections.Generic;

public class ReplyRequest
{
    public int Id { get; set; }

    public string Label { get; set; }

    public DateTime DoneAt { get; set; }

    public bool IsDoneAtEditable { get; set; }

    public List<CaseEditRequest> ElementList { get; set; }

    public int ExtraId { get; set; }

    public int SiteId { get; set; }
}