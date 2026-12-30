// Copyright (c) 2007 - 2021 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
namespace Microting.eFormApi.BasePn.Infrastructure.Models.Application.Case.CaseEdit;

public class CaseEditRequestFieldValue
{
    public dynamic Value { get; set; }

    public int FieldId { get; set; }

    public string FieldType { get; set; }
}