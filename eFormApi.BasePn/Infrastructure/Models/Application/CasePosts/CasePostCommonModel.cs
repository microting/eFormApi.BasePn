// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace Microting.eFormApi.BasePn.Infrastructure.Models.Application.CasePosts;

using System;
using System.Collections.Generic;

public class CasePostCommonModel
{
    public int PostId { get; set; }
    public int CaseId { get; set; }
    public List<string> ToRecipients { get; set; }
    public List<string> ToRecipientsTags { get; set; }
    public DateTime? PostDate { get; set; }
    public string Subject { get; set; }
    public string Text { get; set; }
    public bool AttachReport { get; set; }
    public bool AttachLinkToCase { get; set; }
}