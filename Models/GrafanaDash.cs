using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using static DevExpress.Utils.HashCodeHelper;

namespace TsaEnergy.Models
{
    public class GrafanaDash
    {
        public Meta meta { get; set; }
        public Dashboard dashboard { get; set; }
    }

    public class Alert
    {
        public AlertRuleTags alertRuleTags { get; set; }
        public List<Condition> conditions { get; set; }
        public string executionErrorState { get; set; }
        public string @for { get; set; }
        public string frequency { get; set; }
        public int handler { get; set; }
        public string name { get; set; }
        public string noDataState { get; set; }
        public List<Notification> notifications { get; set; }
    }

    public class AlertRuleTags
    {
        //public string alertRuleTag { get; set; }

    }

    public class Condition
    {
        public Evaluator evaluator { get; set; }
        public Operator @operator { get; set; }
        public Query query { get; set; }
        public Reducer reducer { get; set; }
        public string type { get; set; } // sempre vai ser "query"
    }

    public class Query
    {
        //É montada no codigo com o for, frquency e letra da Metrica
        public List<string> @params { get; set; }
    }

    public class Evaluator
    {
        
        public List<int> @params { get; set; }

        // ISABOVE -esta acima (GT),ISBELOW -esta baixo (LT), ISOUTSIDERANGE -está fora do alcance (outside_range), ISWITHINRANGE-esta dentro do alcance (within_range), HASNOVALUE - nao tem valor(no_value) 
        public string type { get; set; }
    }

    public class Reducer
    {
        public List<object> @params { get; set; }
       
        public string type { get; set; } // avg , max, min , sum, count , last , median, diff, diff_abs,percent_diff,
        //percent_diff_abs, count_non_null
    }

    public class Operator
    {
        public string type { get; set; }
    }

    public class Notification
    {
        public string uid { get; set; }
    }



    public class AliasColors
    {
    }

    public class Annotations
    {
        public List<List> list { get; set; }
    }

    public class Color
    {
        public string mode { get; set; }
    }

    public class Column
    {
        public List<object> parameters { get; set; }
        public string type { get; set; }
    }

    public class Custom
    {
        public bool axisCenteredZero { get; set; }
        public string axisColorMode { get; set; }
        public string axisLabel { get; set; }
        public string axisPlacement { get; set; }
        public int barAlignment { get; set; }
        public string drawStyle { get; set; }
        public int fillOpacity { get; set; }
        public string gradientMode { get; set; }
        public HideFrom hideFrom { get; set; }
        public string lineInterpolation { get; set; }
        public int lineWidth { get; set; }
        public int pointSize { get; set; }
        public ScaleDistribution scaleDistribution { get; set; }
        public string showPoints { get; set; }
        public bool spanNulls { get; set; }
        public Stacking stacking { get; set; }
        public ThresholdsStyle thresholdsStyle { get; set; }
    }
    public class Datasource
    {
        public string type { get; set; }
        public string uid { get; set; }
    }

    public class Dashboard
    {
        public Annotations annotations { get; set; }
        public bool editable { get; set; }
        public int fiscalYearStartMonth { get; set; }
        public object gnetId { get; set; }
        public int graphTooltip { get; set; }
        public int id { get; set; }
        public List<Links> links { get; set; }
        public bool liveNow { get; set; }          
        public List<Panel> panels { get; set; }
        public string refresh { get; set; }
        public int schemaVersion { get; set; }
        public string style { get; set; }
        public List<object> tags { get; set; }
        public Templating templating { get; set; }
        public Time time { get; set; }
        public Timepicker timepicker { get; set; }
        public string timezone { get; set; }
        public string title { get; set; }
        public string uid { get; set; }
        public int version { get; set; }
    }

    public class Defaults
    {
        public Color color { get; set; }
        public Custom custom { get; set; }
        public List<object> mappings { get; set; }        
        public Thresholds thresholds { get; set; }
        public List<object> links { get; set; }
    }

    public class Links
    {
        public string title { get; set; }
        public string url { get; set; }        
    }
    public class FieldConfig
    {
        public Defaults defaults { get; set; } 
        public List<object> overrides { get; set; }    
        public ReduceOptions reduceOptions { get; set; }
    }
    public class ReduceOptions
    {
        public bool values { get; set; }
        public List<string> calcs { get; set; }
        public string fields { get; set; }
    }
    public class ConfigurationMapping
    {
        public string orientation { get; set; }
        public string textMode { get; set; }
        public string colorMode { get; set; }
        public string graphMode { get; set; }
        public string justifyMode { get; set; }
    }
    public class GridPos
    {
        public int h { get; set; }
        public int w { get; set; }
        public int x { get; set; }
        public int y { get; set; }
    }

    public class GroupBy
    {
        public Property property { get; set; }
        public string type { get; set; }
    }

    public class HideFrom
    {
        public bool legend { get; set; }
        public bool tooltip { get; set; }
        public bool viz { get; set; }
    }

    public class Legend
    {
        public List<object> calcs { get; set; }
        public string displayMode { get; set; }
        public string placement { get; set; }
        public bool showLegend { get; set; }
    }

    public class List
    {
        public int builtIn { get; set; }
        public Datasource datasource { get; set; }
        public bool enable { get; set; }
        public bool hide { get; set; }
        public string iconColor { get; set; }
        public string name { get; set; }
        //public Target target { get; set; }
        public string type { get; set; }
    }

    public class Meta
    {
        public string type { get; set; }
        public bool canSave { get; set; }
        public bool canEdit { get; set; }
        public bool canAdmin { get; set; }
        public bool canStar { get; set; }
        public string slug { get; set; }
        public string url { get; set; }
        public DateTime expires { get; set; }
        public DateTime created { get; set; }
        public DateTime updated { get; set; }
        public string updatedBy { get; set; }
        public string createdBy { get; set; }
        public int version { get; set; }
        public bool hasAcl { get; set; }
        public bool isFolder { get; set; }
        public int folderId { get; set; }
        public string folderUid { get; set; }
        public string folderTitle { get; set; }
        public string folderUrl { get; set; }
        public bool provisioned { get; set; }
        public string provisionedExternalId { get; set; }
    }

    public class Options
    {
        public Legend legend { get; set; }
        public Tooltip tooltip { get; set; }
        public string orientation { get; set; }
        
        public ReduceOptions reduceOptions { get; set; }
    }

    public class Panel
    {
            public ConfigurationMapping cfgMapping { get; set; }
            public Datasource datasource { get; set; }
            public FieldConfig fieldConfig { get; set; }
            public GridPos gridPos { get; set; }
            public int id { get; set; }
            public Options options { get; set; }
            //public List<Target> targets { get; set; }
            public List<Target> targets { get; set; }
            public string title { get; set; }
            public string type { get; set; }

    }

    public class Property
    {
        public string type { get; set; }
    }
    public class Step
    {
        public string color { get; set; }
        public int? value { get; set; }
    }

    //public class Target
    //{
    //    public int limit { get; set; }
    //    public bool matchAny { get; set; }
    //    public List<object> tags { get; set; }
    //    public string type { get; set; }
    //}

    public class Target
    {
        public Datasource datasource { get; set; }
        public string editorMode { get; set; }
        public string format { get; set; }
        public bool rawQuery { get; set; }
        public string rawSql { get; set; }
        public string refId { get; set; }
        public Sql sql { get; set; }
    }

    public class Templating
    {
        public List<object> list { get; set; }
    }

    public class Text
    {
    }

    public class Threshold
    {
        public string colorMode { get; set; }
        public bool fill { get; set; }
        public bool line { get; set; }
        public string op { get; set; }
        public int value { get; set; }
        public bool visible { get; set; }
        public string mode { get; set; }
        public List<Step> steps { get; set; }
    }

    public class Time
    {
        public string from { get; set; }
        public string to { get; set; }
    }

    public class Timepicker
    {
    }

    public class Tooltip
    {
        public string mode { get; set; }
        public string sort { get; set; }
    }

    public class Xaxis
    {
        public object buckets { get; set; }
        public string mode { get; set; }
        public object name { get; set; }
        public bool show { get; set; }
        public List<object> values { get; set; }
    }

    public class Yaxis
    {
        public string format { get; set; }
        public object label { get; set; }
        public int logBase { get; set; }
        public object max { get; set; }
        public object min { get; set; }
        public bool show { get; set; }
    }

    public class Yaxis2
    {
        public bool align { get; set; }
        public object alignLevel { get; set; }
    }
    public class Root
    {
        public Annotations annotations { get; set; }
        public bool editable { get; set; }
        public int fiscalYearStartMonth { get; set; }
        public int graphTooltip { get; set; }
        public int id { get; set; }
        public List<object> panelslinks { get; set; }
        public bool liveNow { get; set; }
        public List<Panel> panels { get; set; }
        public bool refresh { get; set; }
        public int schemaVersion { get; set; }
        public string style { get; set; }
        public List<object> tags { get; set; }
        public Templating templating { get; set; }
        public Time time { get; set; }
        public Timepicker timepicker { get; set; }
        public string timezone { get; set; }
        public string title { get; set; }
        public string uid { get; set; }
        public int version { get; set; }
        public string weekStart { get; set; }
    }

    public class ScaleDistribution
    {
        public string type { get; set; }
    }

    public class Sql
    {
        public List<Column> columns { get; set; }
        public List<GroupBy> groupBy { get; set; }
        public int limit { get; set; }
    }

    public class Stacking
    {
        public string group { get; set; }
        public string mode { get; set; }
    }

    public class Thresholds
    {
        public string mode { get; set; }
        public List<Step> steps { get; set; }
    }

    public class ThresholdsStyle
    {
        public string mode { get; set; }
    }


}
