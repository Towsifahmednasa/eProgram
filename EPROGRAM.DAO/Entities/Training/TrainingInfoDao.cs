using System;
using System.Collections.Generic;

namespace EPROGRAM.DAO.Entities.Training
{
    public class TrainingInfoMasterDao
    {
        public int TrainingInfoMasterId { get; set; }

        public string? TrainingName { get; set; }
        public string? VenuAndAddress { get; set; }
        public int ProgramId { get; set; }
        public string ProgramName { get; set; } = string.Empty;

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public int TrainingTeamMasterId { get; set; }
        public string TrainingTeamName { get; set; } = string.Empty;

        public string? TrainingType { get; set; }
        public string? Remarks { get; set; }

        public int? TotalTrainigAttendedPerson { get; set; }

        // Base64 / path / url (based on your implementation choice)
        public string? Attachment { get; set; }

        public int? EntryBy { get; set; }
        public DateTime? EntryDateTime { get; set; }
        public int? UpdateBy { get; set; }
        public DateTime? UpdateDateTime { get; set; }

        public string? FirstApprover { get; set; }
        public DateTime? FirstApproveDate { get; set; }
        public string? SecondApprover { get; set; }
        public DateTime? ApproveDate { get; set; }
        public string? ApprovalStatus { get; set; }
        public string? ReturnRemarks { get; set; }

        public List<TrainerInfoDao> Trainers { get; set; } = new();
        public List<TrainingCostInfoDao> Costs { get; set; } = new();
        public List<TrainingMaterialInfoDao> Materials { get; set; } = new();
        public List<TrainingParticipantDao> Participants { get; set; } = new();
        public List<TrainingParticipantApprovalDao> ApprovalFlows { get; set; } = new();
        public List<TrainingParticipantAttendanceDao> Attendances { get; set; } = new();
    }

    public class TrainerInfoDao
    {
        public int TrainerInfoId { get; set; }
        public string? TrainerName { get; set; }
        public string? TrainerType { get; set; } // Internal / External
        public int TrainingInfoMasterId { get; set; }
    }

    public class TrainingCostInfoDao
    {
        public int TrainigCostInfoId { get; set; }

        public int ParticularId { get; set; }
        public string ParticularName { get; set; } = string.Empty;

        public decimal TrainingCost { get; set; }
        public string? CostAttachment { get; set; } // base64 / path / url
        public string? CostDescription { get; set; }

        public int TrainingInfoMasterId { get; set; }
    }

    public class TrainingMaterialInfoDao
    {
        public int TrainingMaterialInfoId { get; set; }

        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;

        public int? UOMId { get; set; }
        public string UOM { get; set; } = string.Empty;

        public decimal MaterialQuantity { get; set; }
        public int TrainingInfoMasterId { get; set; }
    }

    public class TrainingParticipantDao
    {
        public int TrainingParticipantDetailId { get; set; }
        public int TrainingParticipantRequestId { get; set; }
        public int ProviderId { get; set; }
        public string ProviderCode { get; set; } = string.Empty;
        public string ProviderName { get; set; } = string.Empty;
        public string ProgramName { get; set; } = string.Empty;
        public string MobileNo { get; set; } = string.Empty;
        public string UnionName { get; set; } = string.Empty;
        public string PresentAddress { get; set; } = string.Empty;
        public string ThanaName { get; set; } = string.Empty;
        public string DistrictName { get; set; } = string.Empty;
        public string DivisionName { get; set; } = string.Empty;
        public string EnrolledPerson { get; set; } = string.Empty;
        public int? EnrolledPersonUserId { get; set; }
        public string ApprovalStatus { get; set; } = string.Empty;
        public string? Status { get; set; }
        public int? ProposedPoFoUserId { get; set; }
        public string? ProposedPoFoUserName { get; set; }
    }

    public class TrainingParticipantAttendanceDao
    {
        public DateTime? AttendanceDate { get; set; }
        public int ProviderId { get; set; }
        public string ProviderName { get; set; } = string.Empty;
        public string MobileNo { get; set; } = string.Empty;
        public string PresentAddress { get; set; } = string.Empty;
        public string ThanaName { get; set; } = string.Empty;
        public string DistrictName { get; set; } = string.Empty;
        public string DivisionName { get; set; } = string.Empty;
        public string EnrolledPerson { get; set; } = string.Empty;
    }

    public class TrainingParticipantApprovalDao
    {
        public int TrainingParticipantApprovalId { get; set; }
        public int TrainingParticipantRequestId { get; set; }
        public int Step { get; set; }
        public int UserId { get; set; }
        public string? UserName { get; set; }
        public string? Status { get; set; }
        public int? ActionByUserId { get; set; }
        public DateTime? ActionAt { get; set; }
    }

    public class TrainingProgramDDLDao
    {
        public int ProgramId { get; set; }
        public string ProgramName { get; set; } = string.Empty;
    }

    public class TrainingTeamDDLDao
    {
        public int TrainingTeamMasterId { get; set; }
        public string TrainingName { get; set; } = string.Empty;
    }

    public class TrainingCostParticularDDLDao
    {
        public int ParticularId { get; set; }
        public string ParticularName { get; set; } = string.Empty;
    }

    public class TrainingPoFoUserDDLDao
    {
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
    }
}
