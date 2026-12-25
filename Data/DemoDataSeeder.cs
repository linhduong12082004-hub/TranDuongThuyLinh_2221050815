using DemoMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoMVC.Data;

public static class DemoDataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext db)
    {
        try
        {
            await SeedCatalogsAsync(db);
            await SeedCandidatesAsync(db);
            await SeedExamsAsync(db);
            await SeedRegistrationsAndResultsAsync(db);
            await db.SaveChangesAsync();
        }
        catch
        {
            await db.SaveChangesAsync();
        }
    }

    private static async Task SeedCatalogsAsync(ApplicationDbContext db)
    {
        var languageData = new[]
        {
            ("DEMO-EN","Tieng Anh","Ngoai ngu demo tieng Anh"),
            ("DEMO-CN","Tieng Trung","Ngoai ngu demo tieng Trung"),
            ("DEMO-JP","Tieng Nhat","Ngoai ngu demo tieng Nhat"),
            ("DEMO-KR","Tieng Han","Ngoai ngu demo tieng Han"),
            ("DEMO-FR","Tieng Phap","Ngoai ngu demo tieng Phap"),
            ("DEMO-DE","Tieng Duc","Ngoai ngu demo tieng Duc")
        };
        foreach (var (code,name,description) in languageData)
        {
            if (!await db.Languages.AnyAsync(x => x.Code == code))
                db.Languages.Add(new Language { Code=code, Name=name, Description=description, IsActive=true });
        }

        await db.SaveChangesAsync();

        foreach (var language in await db.Languages.Where(x => x.Code.StartsWith("DEMO-")).ToListAsync())
        {
            foreach (var level in new[] { ("SC","So cap"), ("TC","Trung cap"), ("NC","Nang cao") })
            {
                var code = $"{language.Code}-{level.Item1}";
                if (!await db.LanguageLevels.AnyAsync(x => x.LanguageId == language.Id && x.Code == code))
                    db.LanguageLevels.Add(new LanguageLevel
                    {
                        Code=code,
                        Name=$"{level.Item2} (demo)",
                        Description="Cap trinh do minh hoa, khong quy doi sang khung CEFR hay quy chuan CDR.",
                        LanguageId=language.Id,
                        IsActive=true
                    });
            }
        }

        foreach (var skill in new[]
        {
            ("LISTENING","Nghe",1), ("SPEAKING","Noi",2),
            ("READING","Doc",3), ("WRITING","Viet",4)
        })
        {
            var existing = await db.ExamSkills.FirstOrDefaultAsync(x => x.Code == skill.Item1);
            if (existing == null)
                db.ExamSkills.Add(new ExamSkill { Code=skill.Item1, Name=skill.Item2, SortOrder=skill.Item3, IsActive=true });
            else
            {
                existing.Name=skill.Item2;
                existing.SortOrder=skill.Item3;
            }
        }

        if (!await db.ExamScoreConfigurations.AnyAsync(x => x.Name.StartsWith("DEMO")))
        {
            db.ExamScoreConfigurations.Add(new ExamScoreConfiguration
            {
                Name="DEMO - Cau hinh minh hoa",
                EffectiveFrom=new DateTime(2026,1,1),
                RequiredSkillCount=4,
                MinimumSkillScore=18,
                MinimumTotalScore=72,
                MaximumSkillScore=25,
                MaximumTotalScore=100,
                RoundingRule="Khong lam tron",
                IsActive=false
            });
        }

        for (var i=1;i<=4;i++)
        {
            var code=$"LEVEL_{i}";
            var level=await db.AchievementLevels.FirstOrDefaultAsync(x=>x.Code==code);
            if (level==null)
                db.AchievementLevels.Add(new AchievementLevel
                {
                    Code=code,
                    Name=$"Dat {i}",
                    IsPassed=i>=3,
                    SortOrder=i,
                    IsActive=true,
                    IsDemoData=true
                });
            else
            {
                level.Name=$"Dat {i}";
                level.SortOrder=i;
                level.IsPassed=i>=3;
            }
        }

        await db.SaveChangesAsync();
    }

    private static async Task SeedCandidatesAsync(ApplicationDbContext db)
    {
        var firstNames = new[]{"Nguyen","Tran","Le","Pham","Hoang","Vu","Do","Dang","Bui","Ngo"};
        var middleNames = new[]{"Van","Thi","Minh","Thanh","Ngoc","Quoc","Thu","Hoai","Dinh","Xuan"};
        var lastNames = new[]{"An","Binh","Chau","Dung","Ha","Hung","Khanh","Linh","Mai","Nam","Phong","Quyen","Son","Thao","Tuan","Vy","Yen","Anh","Bao","Cuong"};

        for (var i=1;i<=40;i++)
        {
            var code=$"DEMO-TS-{i:0000}";
            if (await db.Candidates.AnyAsync(x=>x.CandidateCode==code)) continue;
            var first=firstNames[(i-1)%firstNames.Length];
            var middle=middleNames[(i*3-1)%middleNames.Length];
            var last=lastNames[(i*5-1)%lastNames.Length];
            var idNumber=$"DEMO{i:000000000}";
            db.Candidates.Add(new Candidate
            {
                CandidateCode=code,
                FullName=$"{first} {middle} {last}",
                DateOfBirth=new DateTime(1988+(i%14), (i%12)+1, (i%27)+1),
                Gender=i%5==0?"Nu":"Nam",
                IdentityNumber=idNumber,
                Email=$"demo{i:0000}@example.invalid",
                PhoneNumber=$"090{i:07d}",
                Address=$"Dia chi demo {i}, Ha Noi",
                Organization=i%3==0?"Truong Dai hoc Demo":"Don vi Demo",
                IsActive=i%9!=0,
                CreatedAt=new DateTime(2026,1,(i%28)+1),
                IsDemoData=true
            });
        }
        await db.SaveChangesAsync();
    }

    private static async Task SeedExamsAsync(ApplicationDbContext db)
    {
        var languages=await db.Languages.Where(x=>x.Code.StartsWith("DEMO-")).OrderBy(x=>x.Code).ToListAsync();
        var examSpecs=new[]
        {
            ("DEMO-KT-EN","Ky thi Demo Tieng Anh","DEMO-EN"),
            ("DEMO-KT-CN","Ky thi Demo Tieng Trung","DEMO-CN"),
            ("DEMO-KT-JP","Ky thi Demo Tieng Nhat","DEMO-JP"),
            ("DEMO-KT-FR","Ky thi Demo Tieng Phap","DEMO-FR")
        };
        foreach (var spec in examSpecs)
        {
            var language=languages.FirstOrDefault(x=>x.Code==spec.Item3);
            if(language==null) continue;
            var level=await db.LanguageLevels.FirstAsync(x=>x.LanguageId==language.Id);
            var exam=await db.Exams.FirstOrDefaultAsync(x=>x.Code==spec.Item1);
            if (exam==null)
            {
                exam=new Exam
                {
                    Code=spec.Item1,
                    Name=spec.Item2,
                    Description="Ky thi minh hoa DEMO, khong co gia tri nghiep vu that.",
                    LanguageId=language.Id,
                    LanguageLevelId=level.Id,
                    Status="Dang to chuc",
                    IsDemoData=true
                };
                db.Exams.Add(exam);
                await db.SaveChangesAsync();
            }
        }

        var locationsData=new[]
        {
            ("DEMO-DD-01","Dia diem Demo Ha Noi","Ha Noi"),
            ("DEMO-DD-02","Dia diem Demo Hai Duong","Hai Duong"),
            ("DEMO-DD-03","Dia diem Demo Hai Phong","Hai Phong"),
            ("DEMO-DD-04","Dia diem Demo Da Nang","Da Nang")
        };
        foreach (var loc in locationsData)
        {
            if (!await db.ExamLocations.AnyAsync(x=>x.Code==loc.Item1))
                db.ExamLocations.Add(new ExamLocation { Code=loc.Item1,Name=loc.Item2,Address=loc.Item3,IsActive=true,IsDemoData=true });
        }
        await db.SaveChangesAsync();

        foreach (var location in await db.ExamLocations.Where(x=>x.IsDemoData).ToListAsync())
        {
            for(var r=1;r<=3;r++)
            {
                var code=$"{location.Code}-P{r}";
                if(!await db.ExamRooms.AnyAsync(x=>x.ExamLocationId==location.Id&&x.Code==code))
                    db.ExamRooms.Add(new ExamRoom{Code=code,Name=$"Phong Demo {r}",Capacity=20+r*5,ExamLocationId=location.Id,IsActive=true,IsDemoData=true});
            }
        }
        await db.SaveChangesAsync();

        var exams=await db.Exams.Where(x=>x.IsDemoData).Include(x=>x.Language).OrderBy(x=>x.Code).ToListAsync();
        var locations=await db.ExamLocations.Where(x=>x.IsDemoData).Include(x=>x.Rooms).OrderBy(x=>x.Code).ToListAsync();
        if(exams.Count==0 || locations.Count==0) return;
        var statuses=new[]{"Du kien","Dang mo dang ky","Da khoa dang ky","Dang to chuc","Dang cham thi","Cho cong bo","Da hoan thanh"};
        for(var i=0;i<8;i++)
        {
            var code=$"DEMO-DT-{i+1:000}";
            if(await db.ExamSessions.AnyAsync(x=>x.Code==code)) continue;
            var exam=exams.ElementAt(i % exams.Count);
            var location=locations.ElementAt(i % locations.Count);
            var room=location.Rooms.FirstOrDefault();
            db.ExamSessions.Add(new ExamSession
            {
                Code=code,
                Name=$"Dot thi Demo {i+1}",
                ExamId=exam.Id,
                ExamLocationId=location.Id,
                ExamRoomId=room?.Id,
                RegistrationStart=new DateTime(2026,1+((i*2)%10),1),
                RegistrationEnd=new DateTime(2026,2+((i*2)%10),15),
                ExamDate=new DateTime(2026,3+((i*2)%10),Math.Min(20,10+i)),
                MaxCandidates=40,
                Status=statuses[i],
                Note="Du lieu minh hoa - khong co gia tri thi that",
                IsDemoData=true
            });
        }
        await db.SaveChangesAsync();
    }

    private static async Task SeedRegistrationsAndResultsAsync(ApplicationDbContext db)
    {
        var candidates=await db.Candidates.Where(x=>x.IsDemoData).OrderBy(x=>x.CandidateCode).ToListAsync();
        var sessions=await db.ExamSessions.Where(x=>x.IsDemoData).Include(x=>x.Exam).OrderBy(x=>x.Code).ToListAsync();
        var statuses=new[]{"Chua xac nhan","Dang kiem tra","Hop le","Khong hop le","Da xac nhan","Da huy"};
        var rand=new Random(20261225);

        for(var i=0;i<50;i++)
        {
            var code=$"DEMO-DK-{i+1:000}";
            if(await db.ExamRegistrations.AnyAsync(x=>x.Code==code)) continue;
            var candidate=candidates[i%candidates.Count];
            var session=sessions[i%sessions.Count];
            db.ExamRegistrations.Add(new ExamRegistration
            {
                Code=code,
                RegistrationNumber=$"DEMO-SBD-{i+1:000}",
                CandidateId=candidate.Id,
                ExamId=session.ExamId,
                ExamSessionId=session.Id,
                RegistrationDate=new DateTime(2026,1+(i%10),1+(i%20)),
                Status=statuses[i%statuses.Length],
                ConfirmedAt=i%6==4?new DateTime(2026,2+(i%10),5):null,
                ReceivedById="DEMO-RECEIVER",
                Note="Ho so dang ky DEMO",
                IsDemoData=true
            });
        }
        await db.SaveChangesAsync();

        var registrations=await db.ExamRegistrations.Where(x=>x.IsDemoData)
            .Include(x=>x.Candidate).Include(x=>x.ExamSession).Where(x=>x.Status!="Da huy"&&x.Status!="Khong hop le")
            .OrderBy(x=>x.Code).Take(35).ToListAsync();
        var resultStatuses=new[]{"Da nhap du diem","Cho phe duyet","Da phe duyet","Da cong bo","Dang cho phuc khao"};
        for(var i=0;i<registrations.Count;i++)
        {
            var code=$"DEMO-KQ-{i+1:000}";
            if(await db.ExamResults.AnyAsync(x=>x.Code==code)) continue;
            var listening=(decimal)(15+rand.Next(11));
            var speaking=(decimal)(15+rand.Next(11));
            var reading=(decimal)(15+rand.Next(11));
            var writing=(decimal)(15+rand.Next(11));
            db.ExamResults.Add(new ExamResult
            {
                Code=code,
                ExamRegistrationId=registrations[i].Id,
                ListeningScore=listening,
                SpeakingScore=speaking,
                ReadingScore=reading,
                WritingScore=writing,
                TotalScore=listening+speaking+reading+writing,
                Status=resultStatuses[i%resultStatuses.Length],
                ResultLabel="Du lieu DEMO chua xac nhan",
                EnteredAt=new DateTime(2026,4+(i%8),10+(i%10)),
                EnteredById="DEMO-EXAMINER",
                Note="Ket qua minh hoa; khong cong bo quy che chinh thuc",
                IsDemoData=true
            });
        }
        await db.SaveChangesAsync();

        var results=await db.ExamResults.Where(x=>x.IsDemoData).Include(x=>x.ExamRegistration).OrderBy(x=>x.Code).Take(8).ToListAsync();
        var appealStatuses=new[]{"Moi tiep nhan","Cho kiem tra","Dang xu ly","Cho phe duyet","Chap nhan thay doi diem","Khong thay doi diem","Tu choi","Hoan thanh"};
        for(var i=0;i<results.Count;i++)
        {
            var code=$"DEMO-PK-{i+1:000}";
            if(await db.AppealRequests.AnyAsync(x=>x.Code==code)) continue;
            var skill=i%3==0?"Nghe":i%3==1?"Doc":"Viet";
            var field=skill=="Nghe"?("LISTENING",results[i].ListeningScore):(skill=="Doc"?("READING",results[i].ReadingScore):("WRITING",results[i].WritingScore));
            var reassessed=field.Item2+(i%2==0?1:-1);
            reassessed=Math.Clamp(reassessed,0,25);
            var appeal=new AppealRequest
            {
                Code=code,
                ExamResultId=results[i].Id,
                RequestedSkills=skill,
                Reason="Yeu cau phuc khao du lieu minh hoa",
                Status=appealStatuses[i],
                ReassessedListening=field.Item1=="LISTENING"?reassessed:null,
                ReassessedReading=field.Item1=="READING"?reassessed:null,
                ReassessedWriting=field.Item1=="WRITING"?reassessed:null,
                ReceivedById="DEMO-APPEAL-STAFF",
                SubmittedAt=new DateTime(2026,8,2+i),
                CompletedAt=i>=6?new DateTime(2026,8,10+i):null,
                Note="Bản DEMO – không có giá trị nghiệp vụ chính thức",
                IsDemoData=true
            };
            db.AppealRequests.Add(appeal);
            await db.SaveChangesAsync();
            db.AppealHistories.Add(new AppealHistory
            {
                AppealRequestId=appeal.Id,
                Status=appeal.Status,
                Note="Seed lịch sử DEMO",
                ChangedById="DEMO-SEEDER",
                ChangedAt=appeal.SubmittedAt
            });
        }
        await db.SaveChangesAsync();

        var levels=await db.AchievementLevels.Where(x=>x.IsDemoData).OrderBy(x=>x.SortOrder).ToListAsync();
        var certificateResults=await db.ExamResults.Where(x=>x.IsDemoData).OrderBy(x=>x.Code).Take(8).ToListAsync();
        for(var i=0;i<certificateResults.Count;i++)
        {
            var code=$"DEMO-CERT-{i+1:000}";
            if(await db.CertificateIssues.AnyAsync(x=>x.Code==code)) continue;
            db.CertificateIssues.Add(new CertificateIssue
            {
                Code=code,
                ExamResultId=certificateResults[i].Id,
                AchievementLevelId=levels[i%levels.Count].Id,
                Status=i%3==0?"Nhap":i%3==1?"Cho phe duyet":"Ban DEMO",
                IssuedAt=i%3==2?new DateTime(2026,9,1+i):null,
                ApprovedById=i%3==2?"DEMO-CERT-STAFF":null,
                Note="BẢN DEMO – KHÔNG CÓ GIÁ TRỊ PHÁP LÝ.",
                IsDemoData=true
            });
        }
        await db.SaveChangesAsync();
    }
}
