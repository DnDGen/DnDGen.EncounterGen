using DnDGen.EncounterGen.Generators;
using DnDGen.EncounterGen.Generators.Exceptions;
using DnDGen.EncounterGen.IoC;
using DnDGen.EncounterGen.Models;
using Ninject;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;

namespace DnDGen.EncounterGen.Tests.Integration
{
    [TestFixture]
    public partial class ReadmeTests : IntegrationTests
    {
        private const string ThemeSongBadge = "[![Theme Song](https://img.shields.io/badge/theme_song-Suno-ff69b4)]";
        private const string RecordUrl = "https://github.com/DnDGen/DnDGen.EncounterGen/blob/main/docs/theme-song/README.md";
        private const BindingFlags DeclaredPublicMembers = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;

        private static readonly Type[] PublicTypes = typeof(Encounter).Assembly.GetExportedTypes();
        private static readonly Dictionary<Type, string> TypeKeywords = new()
        {
            [typeof(bool)] = "bool",
            [typeof(char)] = "char",
            [typeof(double)] = "double",
            [typeof(int)] = "int",
            [typeof(long)] = "long",
            [typeof(object)] = "object",
            [typeof(string)] = "string",
            [typeof(void)] = "void",
        };

        private string[] _readme;

        [OneTimeSetUp]
        public void ReadReadme()
        {
            var path = Path.Combine(TestContext.CurrentContext.TestDirectory, "README.md");
            _readme = File.ReadAllLines(path);
        }

        [Test]
        public void GettingTheGenerators()
        {
            var newKernel = new StandardKernel();
            EncounterGenModuleLoader.LoadModules(newKernel);

            Assert.That(newKernel.Get<IEncounterGenerator>(), Is.Not.Null);
            Assert.That(newKernel.Get<IEncounterValidator>(), Is.Not.Null);
        }

        [Test]
        public void GeneratingAnEncounter()
        {
            var encounterGenerator = GetNewInstanceOf<IEncounterGenerator>();
            var encounterValidator = GetNewInstanceOf<IEncounterValidator>();

            var specifications = new EncounterSpecifications
            {
                Environment = EnvironmentConstants.Forest,
                Temperature = EnvironmentConstants.Temperatures.Temperate,
                TimeOfDay = EnvironmentConstants.TimesOfDay.Night,
                Level = 15,
                AllowAquatic = true,
                CreatureTypeFilters = [EncounterCreatureConstants.Types.Undead],
            };

            Assert.That(encounterValidator.ValidEncounterExists(specifications), Is.True);

            var encounter = encounterGenerator.Generate(specifications);

            Assert.That(encounter.Description, Is.Not.Empty);
            Assert.That(encounter.Creatures, Is.Not.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.EqualTo(15));
        }

        [Test]
        public void GeneratingAnEncounter_WithNoSpecifications_IsImpossible()
        {
            var encounterGenerator = GetNewInstanceOf<IEncounterGenerator>();
            var encounterValidator = GetNewInstanceOf<IEncounterValidator>();
            var specifications = new EncounterSpecifications();

            Assert.That(specifications.IsValid(), Is.False);
            Assert.That(encounterValidator.ValidEncounterExists(specifications), Is.False);
            Assert.That(() => encounterGenerator.Generate(specifications), Throws.InstanceOf<ImpossibleEncounterException>());
        }

        [TestCase(EncounterSpecifications.MinimumLevel, true)]
        [TestCase(EncounterSpecifications.MaximumLevel, true)]
        [TestCase(EncounterSpecifications.MinimumLevel - 1, false)]
        [TestCase(EncounterSpecifications.MaximumLevel + 1, false)]
        public void LevelsFromMinimumToMaximumAreValid(int level, bool expected)
        {
            Assert.That(EncounterSpecifications.LevelIsValid(level), Is.EqualTo(expected));
        }

        [Test]
        public void SpecificationsDefaults()
        {
            var specifications = new EncounterSpecifications();

            Assert.That(specifications.Environment, Is.Empty);
            Assert.That(specifications.Temperature, Is.Empty);
            Assert.That(specifications.TimeOfDay, Is.Empty);
            Assert.That(specifications.Level, Is.Zero);
            Assert.That(specifications.AllowAquatic, Is.False);
            Assert.That(specifications.AllowUnderground, Is.False);
            Assert.That(specifications.CreatureTypeFilters, Is.Empty);
        }

        [Test]
        public void SpecificationsDescribeThemselves()
        {
            var specifications = new EncounterSpecifications
            {
                Environment = EnvironmentConstants.Forest,
                Temperature = EnvironmentConstants.Temperatures.Temperate,
                TimeOfDay = EnvironmentConstants.TimesOfDay.Night,
                Level = 15,
                AllowAquatic = true,
                CreatureTypeFilters = [EncounterCreatureConstants.Types.Undead],
            };

            Assert.That(specifications.SpecificEnvironment, Is.EqualTo("TemperateForest"));
            Assert.That(specifications.Summary, Is.EqualTo("Level 15 Temperate Forest Night, allowing aquatic, allowing [Undead]"));
        }

        [Test]
        public void EncounterDefaults()
        {
            var encounter = new Encounter();

            Assert.That(encounter.Description, Is.Null);
            Assert.That(encounter.Creatures, Is.Empty);
            Assert.That(encounter.Characters, Is.Empty);
            Assert.That(encounter.Treasures, Is.Empty);
            Assert.That(encounter.TargetEncounterLevel, Is.Zero);
            Assert.That(encounter.AverageEncounterLevel, Is.Zero);
            Assert.That(encounter.ActualEncounterLevel, Is.Zero);
        }

        [TestCase(-5, DifficultyConstants.VeryEasy)]
        [TestCase(-1, DifficultyConstants.Easy)]
        [TestCase(0, DifficultyConstants.Challenging)]
        [TestCase(1, DifficultyConstants.VeryDifficult)]
        [TestCase(4, DifficultyConstants.VeryDifficult)]
        [TestCase(5, DifficultyConstants.Overpowering)]
        [TestCase(-4, DifficultyConstants.Easy)]
        public void DifficultyComparesLevelsToTheTarget(int difference, string expected)
        {
            var encounter = new Encounter { TargetEncounterLevel = 10, AverageEncounterLevel = 10 + difference, ActualEncounterLevel = 10 + difference };

            Assert.That(encounter.AverageDifficulty, Is.EqualTo(expected));
            Assert.That(encounter.ActualDifficulty, Is.EqualTo(expected));
        }

        [Test]
        public void EncounterCreatureDefaults()
        {
            var creature = new EncounterCreature();

            Assert.That(creature.Name, Is.Empty);
            Assert.That(creature.Description, Is.Empty);
            Assert.That(creature.Quantity, Is.Zero);
            Assert.That(creature.ChallengeRating, Is.Empty);
        }

        [Test]
        public void ThemeSong_HasBadgeBesideTheBuildBadge()
        {
            var buildBadgeLine = _readme.FirstOrDefault(line => line.StartsWith("[![Build Status]")) ?? string.Empty;
            Assert.That(buildBadgeLine, Does.Contain($" {ThemeSongBadge}(https://suno.com/s/"));
        }

        [Test]
        public void ThemeSong_HasSectionAtTheEnd()
        {
            var headings = GetLinesOutsideCodeBlocks(_readme).Where(line => line.StartsWith("## "));
            Assert.That(headings.LastOrDefault(), Is.EqualTo("## Theme Song"));
        }

        [Test]
        public void ThemeSong_LinksToTheRecord()
        {
            var links = GetLinks(_readme);
            Assert.That(links, Does.Contain(RecordUrl));

            var recordPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "docs", "theme-song", "README.md");
            Assert.That(recordPath, Does.Exist);
        }

        [Test]
        public void ThemeSong_LinksToTheSameSongAsTheRecord()
        {
            var recordPath = Path.Combine(TestContext.CurrentContext.TestDirectory, "docs", "theme-song", "README.md");
            var record = File.ReadAllLines(recordPath);
            string[] recordSongs = [.. GetLinks(record).Where(IsSunoLink).Distinct()];
            string[] readmeSongs = [.. GetLinks(_readme).Where(IsSunoLink).Distinct()];

            Assert.That(recordSongs, Has.Exactly(1).Items, "The record needs to link to one song");
            Assert.That(readmeSongs, Is.EqualTo(recordSongs));
        }

        [Test]
        public void DocumentLinks_AreAbsolute()
        {
            var relativeLinks = GetLinks(_readme).Where(link => !link.StartsWith("http://") && !link.StartsWith("https://"));
            Assert.That(relativeLinks, Is.Empty, "Relative links don't work on NuGet");
        }

        [Test]
        public void Constructors_AreAllDocumented()
        {
            var constructors = PublicTypes
                .Where(type => !IsConstantsClass(type) && !HasOnlyStaticMembers(type))
                .SelectMany(type => type.GetConstructors().Select(constructor => $"{WriteTypeName(type)}.{WriteMember(constructor)}"));

            Assert.That(GetDocumented("Constructor"), Is.EquivalentTo(constructors));
        }

        [Test]
        public void Methods_AreAllDocumented()
        {
            var methods = PublicTypes
                .SelectMany(type => type.GetMethods(DeclaredPublicMembers)
                    .Where(method => !method.IsSpecialName && !OverridesObject(method))
                    .Select(method => $"{WriteTypeName(type)}.{WriteMember(method)}"));

            Assert.That(GetDocumented("Method"), Is.EquivalentTo(methods));
        }

        [Test]
        public void Properties_AreAllDocumented()
        {
            var members = PublicTypes.SelectMany(type =>
            {
                var fields = IsConstantsClass(type) ? [] : type.GetFields(DeclaredPublicMembers).Select(field => field.Name);
                var properties = type.GetProperties(DeclaredPublicMembers).Select(property => property.Name);

                return fields.Concat(properties).Select(member => $"{WriteTypeName(type)}.{member}");
            });

            Assert.That(GetDocumented("Property"), Is.EquivalentTo(members));
        }

        [Test]
        public void ConstantsClasses_AreAllDocumented()
        {
            var constantsClasses = PublicTypes.Where(IsConstantsClass).Select(WriteTypeName);
            Assert.That(GetTableRows("Constants").SelectMany(GetCodeSpans), Is.EquivalentTo(constantsClasses));
        }

        private static bool IsConstantsClass(Type type) => type.IsAbstract
            && type.IsSealed
            && (type.Name.EndsWith("Constants") || (type.DeclaringType != null && IsConstantsClass(type.DeclaringType)));

        //INFO: A class whose only members are static has nothing to construct, so its implicit constructor is not documented
        private static bool HasOnlyStaticMembers(Type type)
        {
            var members = type.GetMembers(DeclaredPublicMembers).Where(member => member is not ConstructorInfo).ToArray();
            return members.Length > 0 && members.All(IsStatic);
        }

        private static bool IsStatic(MemberInfo member) => member switch
        {
            MethodInfo method => method.IsStatic,
            PropertyInfo property => property.GetMethod?.IsStatic ?? property.SetMethod.IsStatic,
            FieldInfo field => field.IsStatic,
            _ => false,
        };

        private static bool OverridesObject(MethodInfo method) => method.GetBaseDefinition().DeclaringType == typeof(object);

        private static string WriteTypeName(Type type) => type.DeclaringType == null ? type.Name : $"{WriteTypeName(type.DeclaringType)}.{type.Name}";

        private string[] GetDocumented(string kind) => [.. GetTableRows(kind)
            .SelectMany(row => CodeSpanPartialRegex().Matches(row.Cells[0]).Select(match => $"{row.Heading}.{match.Groups[1].Value}"))];

        private static string[] GetCodeSpans(TableRow row) => [.. CodeSpanPartialRegex().Matches(row.Cells[0]).Select(match => match.Groups[1].Value)];

        private IEnumerable<TableRow> GetTableRows(string kind)
        {
            var heading = string.Empty;
            string[] header = [];

            foreach (var line in GetLinesOutsideCodeBlocks(_readme))
            {
                if (line.StartsWith('#'))
                    heading = line.TrimStart('#').Trim().Trim('`');

                if (!line.StartsWith('|'))
                {
                    header = [];
                    continue;
                }

                string[] cells = [.. line.Trim().Trim('|').Split('|').Select(cell => cell.Trim())];

                if (header.Length == 0)
                    header = cells;
                else if (header[0] == kind && !cells[0].StartsWith("---"))
                    yield return new TableRow(heading, cells);
            }
        }

        private static string WriteMember(MethodBase member)
        {
            var name = member is ConstructorInfo ? member.DeclaringType.Name : member.Name;

            if (member.IsGenericMethod)
                name += $"<{string.Join(", ", member.GetGenericArguments().Select(WriteType))}>";

            var parameters = member.GetParameters().Select(WriteParameter);

            return $"{name}({string.Join(", ", parameters)})";
        }

        private static string WriteParameter(ParameterInfo parameter)
        {
            var written = $"{WriteType(parameter.ParameterType)} {parameter.Name}";

            if (parameter.IsDefined(typeof(ParamArrayAttribute)))
                written = $"params {written}";

            if (parameter.HasDefaultValue)
                written += $" = {WriteValue(parameter.DefaultValue)}";

            return written;
        }

        private static string WriteType(Type type)
        {
            if (Nullable.GetUnderlyingType(type) is Type underlyingType)
                return $"{WriteType(underlyingType)}?";

            if (type.IsArray)
                return $"{WriteType(type.GetElementType())}[]";

            if (type.IsGenericType)
                return $"{type.Name[..type.Name.IndexOf('`')]}<{string.Join(", ", type.GetGenericArguments().Select(WriteType))}>";

            return TypeKeywords.GetValueOrDefault(type, type.Name);
        }

        private static string WriteValue(object value) => value switch
        {
            null => "null",
            bool boolean => boolean ? "true" : "false",
            char character => $"'{character.ToString().Replace("\\", "\\\\")}'",
            string text => $"\"{text}\"",
            _ => Convert.ToString(value, CultureInfo.InvariantCulture),
        };

        private static bool IsSunoLink(string link) => link.StartsWith("https://suno.com/");

        private static string[] GetLinks(IEnumerable<string> lines)
        {
            var links = GetLinesOutsideCodeBlocks(lines)
                .SelectMany(line => MarkdownLinkPartialRegex().Matches(line).Concat(HtmlLinkPartialRegex().Matches(line)))
                .Select(match => match.Groups[1].Value);

            return [.. links];
        }

        private static IEnumerable<string> GetLinesOutsideCodeBlocks(IEnumerable<string> lines)
        {
            var inCodeBlock = false;

            foreach (var line in lines)
            {
                if (line.StartsWith("```"))
                    inCodeBlock = !inCodeBlock;
                else if (!inCodeBlock)
                    yield return line;
            }
        }

        private record TableRow(string Heading, string[] Cells);

        [GeneratedRegex("`([^`]+)`")]
        private static partial Regex CodeSpanPartialRegex();

        [GeneratedRegex(@"\]\(([^)\s]+)\)")]
        private static partial Regex MarkdownLinkPartialRegex();

        [GeneratedRegex(@"(?:href|src)=""([^""]+)""")]
        private static partial Regex HtmlLinkPartialRegex();
    }
}
