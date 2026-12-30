// Copyright (c) 2007 - 2020 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace Microting.eFormApi.BasePn.Infrastructure.Models.Application.CasePosts;

public class CasePostsRequestCommonModel
{
    public int? CaseId { get; set; }
    public int? TemplateId { get; set; }
    public int PageSize { get; set; }
    public int Offset { get; set; }
}