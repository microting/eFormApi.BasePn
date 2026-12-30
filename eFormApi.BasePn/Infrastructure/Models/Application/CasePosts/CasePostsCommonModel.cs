// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace Microting.eFormApi.BasePn.Infrastructure.Models.Application.CasePosts;

using System.Collections.Generic;

public class CasePostsCommonModel
{
    public int Total { get; set; }

    public List<CasePostCommonModel> Entities { get; set; }
        = new List<CasePostCommonModel>();
}