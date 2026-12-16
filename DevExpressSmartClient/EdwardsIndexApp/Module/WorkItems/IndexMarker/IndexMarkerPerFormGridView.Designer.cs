
//===============================================================================
// Microsoft patterns & practices
// CompositeUI Application Block
//===============================================================================
// Copyright (c) Microsoft Corporation.  All rights reserved.
// THIS CODE AND INFORMATION IS PROVIDED "AS IS" WITHOUT WARRANTY
// OF ANY KIND, EITHER EXPRESSED OR IMPLIED, INCLUDING BUT NOT
// LIMITED TO THE IMPLIED WARRANTIES OF MERCHANTABILITY AND
// FITNESS FOR A PARTICULAR PURPOSE.
//===============================================================================

//using IndexMarker=EdwardsIndexAppCommon.IndexMarker;

namespace EdwardsIndexAppModule.WorkItems.IndexMarker
{
	partial class IndexMarkerPerFormGridView
	{
		/// <summary> 
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary> 
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Component Designer generated code

		/// <summary> 
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			//this.IndexMarkerBindingSource = new System.Windows.Forms.BindingSource(this.components);

			this.gridIndexMarker = new DevExpress.XtraGrid.GridControl();
			this.gridIndexMarkerView = new DevExpress.XtraGrid.Views.Grid.GridView();
			

            this.gridColumnAlphanumericTag = new DevExpress.XtraGrid.Columns.GridColumn();
			
            this.gridColumnDateCreated = new DevExpress.XtraGrid.Columns.GridColumn();
            this.riDateCreated = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
			

		// Relation definitions

            DevExpress.XtraGrid.GridLevelNode gridLevelNodeBookCoordinate = new DevExpress.XtraGrid.GridLevelNode();

            this.gridBookCoordinateView = new DevExpress.XtraGrid.Views.Grid.GridView();
		
		

            this.gridColumnDetailBookCoordinateBookName = new DevExpress.XtraGrid.Columns.GridColumn();
		
            this.gridColumnDetailBookCoordinatePage = new DevExpress.XtraGrid.Columns.GridColumn();
		
            this.gridColumnDetailBookCoordinateSubject = new DevExpress.XtraGrid.Columns.GridColumn();
		
            this.gridColumnDetailBookCoordinateChapter = new DevExpress.XtraGrid.Columns.GridColumn();
		
            this.gridColumnDetailBookCoordinateVerse = new DevExpress.XtraGrid.Columns.GridColumn();
		

	//lbErrCodes LB_STDCALL OnActionButton_evt_BookCoordinate_IndexMarker(lb_I_Unknown* uk);
	
            DevExpress.XtraGrid.GridLevelNode gridLevelNodeAnnotation = new DevExpress.XtraGrid.GridLevelNode();

            this.gridAnnotationView = new DevExpress.XtraGrid.Views.Grid.GridView();
		
		

            this.gridColumnDetailAnnotationText = new DevExpress.XtraGrid.Columns.GridColumn();
		
            this.gridColumnDetailAnnotationDateCreated = new DevExpress.XtraGrid.Columns.GridColumn();
		
            this.riDetailAnnotationDateCreated = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
			

	//lbErrCodes LB_STDCALL OnActionButton_evt_Annotation_IndexMarker(lb_I_Unknown* uk);
	
            ((System.ComponentModel.ISupportInitialize)(this.riDateCreated)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.riDateCreated.CalendarTimeProperties)).BeginInit();
			







		// Begin Init for relation definitions


	//lbErrCodes LB_STDCALL OnActionButton_evt_BookCoordinate_IndexMarker(lb_I_Unknown* uk);
	
			((System.ComponentModel.ISupportInitialize)(this.riDetailAnnotationDateCreated)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.riDetailAnnotationDateCreated.CalendarTimeProperties)).BeginInit();
			

	//lbErrCodes LB_STDCALL OnActionButton_evt_Annotation_IndexMarker(lb_I_Unknown* uk);
	







			//((System.ComponentModel.ISupportInitialize)(this.IndexMarkerBindingSource)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.gridIndexMarker)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.gridIndexMarkerView)).BeginInit();
			this.SuspendLayout();
			// 
			// IndexMarkerBindingSource
			// 


			//this.IndexMarkerBindingSource.DataSource = typeof(EdwardsIndexAppCommon.IndexMarker);
			// 
			// gridIndexMarker
			// 
			
		// Relation definitions

// This table = IndexMarker
// To what = BookCoordinate
// ThisFormularFormularID = 26
// DetailFormularFormularID = 27
// tablename = BookCoordinate
// name = IndexMarker
// fkname = AlphanumericTag
// fktable = IndexMarker
            gridLevelNodeBookCoordinate.LevelTemplate = this.gridBookCoordinateView;
            gridLevelNodeBookCoordinate.RelationName = "BookCoordinate_IndexMarker";
			this.gridBookCoordinateView.ViewCaption = "BookCoordinate";
            this.gridIndexMarker.LevelTree.Nodes.AddRange(new DevExpress.XtraGrid.GridLevelNode[] { gridLevelNodeBookCoordinate });
		

	//lbErrCodes LB_STDCALL OnActionButton_evt_BookCoordinate_IndexMarker(lb_I_Unknown* uk);
	
// This table = IndexMarker
// To what = Annotation
// ThisFormularFormularID = 26
// DetailFormularFormularID = 28
// tablename = Annotation
// name = IndexMarker
// fkname = AlphanumericTag
// fktable = IndexMarker
            gridLevelNodeAnnotation.LevelTemplate = this.gridAnnotationView;
            gridLevelNodeAnnotation.RelationName = "Annotation_IndexMarker";
			this.gridAnnotationView.ViewCaption = "Annotation";
            this.gridIndexMarker.LevelTree.Nodes.AddRange(new DevExpress.XtraGrid.GridLevelNode[] { gridLevelNodeAnnotation });
		

	//lbErrCodes LB_STDCALL OnActionButton_evt_Annotation_IndexMarker(lb_I_Unknown* uk);
	
			
			
			
			
			this.gridIndexMarker.Dock = System.Windows.Forms.DockStyle.Fill;
			this.gridIndexMarker.EmbeddedNavigator.Name = "";
			this.gridIndexMarker.Location = new System.Drawing.Point(0, 0);
			this.gridIndexMarker.MainView = this.gridIndexMarkerView;
			this.gridIndexMarker.Name = "gridIndexMarker";
			this.gridIndexMarker.Size = new System.Drawing.Size(445, 271);
			this.gridIndexMarker.TabIndex = 2;
			this.gridIndexMarker.ShowOnlyPredefinedDetails = true;
            this.gridIndexMarker.UseEmbeddedNavigator = true;

			this.gridIndexMarker.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
			                                                                                        	this.gridIndexMarkerView});

																										

            this.gridIndexMarker.RepositoryItems.Add(this.riDateCreated);
			

		// Relation definitions

			this.gridIndexMarker.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
			                                                                                        	this.gridBookCoordinateView});
		

	//lbErrCodes LB_STDCALL OnActionButton_evt_BookCoordinate_IndexMarker(lb_I_Unknown* uk);
	
			this.gridIndexMarker.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
			                                                                                        	this.gridAnnotationView});
		

	//lbErrCodes LB_STDCALL OnActionButton_evt_Annotation_IndexMarker(lb_I_Unknown* uk);
	
	
			// 
			// gridIndexMarkerView
			// 

this.gridIndexMarkerView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {this.gridColumnAlphanumericTag});
			
this.gridIndexMarkerView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {this.gridColumnDateCreated});
			

		// Relation definitions

            this.gridBookCoordinateView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top;
            this.gridBookCoordinateView.OptionsView.ShowAutoFilterRow = true;
            this.gridBookCoordinateView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True;


            this.gridBookCoordinateView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {this.gridColumnDetailBookCoordinateBookName});
	
            this.gridBookCoordinateView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {this.gridColumnDetailBookCoordinatePage});
	
            this.gridBookCoordinateView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {this.gridColumnDetailBookCoordinateSubject});
	
            this.gridBookCoordinateView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {this.gridColumnDetailBookCoordinateChapter});
	
            this.gridBookCoordinateView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {this.gridColumnDetailBookCoordinateVerse});
	

	//lbErrCodes LB_STDCALL OnActionButton_evt_BookCoordinate_IndexMarker(lb_I_Unknown* uk);
	
            this.gridAnnotationView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top;
            this.gridAnnotationView.OptionsView.ShowAutoFilterRow = true;
            this.gridAnnotationView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True;


            this.gridAnnotationView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {this.gridColumnDetailAnnotationText});
	
            this.gridAnnotationView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {this.gridColumnDetailAnnotationDateCreated});
	

	//lbErrCodes LB_STDCALL OnActionButton_evt_Annotation_IndexMarker(lb_I_Unknown* uk);
	
            // 
            // gridColumnAlphanumericTag
            // 
            this.gridColumnAlphanumericTag.Caption = "AlphanumericTag";
            this.gridColumnAlphanumericTag.Name = "gridColumnAlphanumericTag";
            this.gridColumnAlphanumericTag.FieldName = "_AlphanumericTag";
            this.gridColumnAlphanumericTag.Visible = true;
            //this.gridColumnAlphanumericTag.VisibleIndex = 0;
			
            // 
            // gridColumnDateCreated
            // 
            this.gridColumnDateCreated.Caption = "DateCreated";
            this.gridColumnDateCreated.Name = "gridColumnDateCreated";
            this.gridColumnDateCreated.FieldName = "_DateCreated";
            this.gridColumnDateCreated.Visible = true;
            //this.gridColumnDateCreated.VisibleIndex = 1;
            this.gridColumnDateCreated.ColumnEdit = this.riDateCreated;
            this.gridColumnDateCreated.DisplayFormat.FormatString = "G";
            this.gridColumnDateCreated.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;

			// 
            // riDateCreated
            // 
            this.riDateCreated.AutoHeight = false;
            this.riDateCreated.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.riDateCreated.CalendarTimeEditing = DevExpress.Utils.DefaultBoolean.True;
            this.riDateCreated.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.riDateCreated.FirstDayOfWeek = System.DayOfWeek.Monday;
            this.riDateCreated.Name = "riDateCreated";
            this.riDateCreated.Mask.EditMask = "G";

			
			

		// Relation settings for detail grid columns

	
            // 
            // gridColumnDetailBookCoordinateBookName
            // 
            this.gridColumnDetailBookCoordinateBookName.Caption = "BookName";
            this.gridColumnDetailBookCoordinateBookName.Name = "gridColumnDetailBookCoordinateBookName";
            this.gridColumnDetailBookCoordinateBookName.FieldName = "_BookName";
            this.gridColumnDetailBookCoordinateBookName.Visible = true;
            //this.gridColumnDetailBookCoordinateBookName.VisibleIndex = 0;

			
            // 
            // gridColumnDetailBookCoordinatePage
            // 
            this.gridColumnDetailBookCoordinatePage.Caption = "Page";
            this.gridColumnDetailBookCoordinatePage.Name = "gridColumnDetailBookCoordinatePage";
            this.gridColumnDetailBookCoordinatePage.FieldName = "_Page";
            this.gridColumnDetailBookCoordinatePage.Visible = true;
            //this.gridColumnDetailBookCoordinatePage.VisibleIndex = 1;

			
            // 
            // gridColumnDetailBookCoordinateSubject
            // 
            this.gridColumnDetailBookCoordinateSubject.Caption = "Subject";
            this.gridColumnDetailBookCoordinateSubject.Name = "gridColumnDetailBookCoordinateSubject";
            this.gridColumnDetailBookCoordinateSubject.FieldName = "_Subject";
            this.gridColumnDetailBookCoordinateSubject.Visible = true;
            //this.gridColumnDetailBookCoordinateSubject.VisibleIndex = 2;

			
            // 
            // gridColumnDetailBookCoordinateChapter
            // 
            this.gridColumnDetailBookCoordinateChapter.Caption = "Chapter";
            this.gridColumnDetailBookCoordinateChapter.Name = "gridColumnDetailBookCoordinateChapter";
            this.gridColumnDetailBookCoordinateChapter.FieldName = "_Chapter";
            this.gridColumnDetailBookCoordinateChapter.Visible = true;
            //this.gridColumnDetailBookCoordinateChapter.VisibleIndex = 3;

			
            // 
            // gridColumnDetailBookCoordinateVerse
            // 
            this.gridColumnDetailBookCoordinateVerse.Caption = "Verse";
            this.gridColumnDetailBookCoordinateVerse.Name = "gridColumnDetailBookCoordinateVerse";
            this.gridColumnDetailBookCoordinateVerse.FieldName = "_Verse";
            this.gridColumnDetailBookCoordinateVerse.Visible = true;
            //this.gridColumnDetailBookCoordinateVerse.VisibleIndex = 4;

			

	//lbErrCodes LB_STDCALL OnActionButton_evt_BookCoordinate_IndexMarker(lb_I_Unknown* uk);
	
            // 
            // gridColumnDetailAnnotationText
            // 
            this.gridColumnDetailAnnotationText.Caption = "Text";
            this.gridColumnDetailAnnotationText.Name = "gridColumnDetailAnnotationText";
            this.gridColumnDetailAnnotationText.FieldName = "_Text";
            this.gridColumnDetailAnnotationText.Visible = true;
            //this.gridColumnDetailAnnotationText.VisibleIndex = 0;

			
            // 
            // gridColumnDetailAnnotationDateCreated
            // 
            this.gridColumnDetailAnnotationDateCreated.Caption = "DateCreated";
            this.gridColumnDetailAnnotationDateCreated.Name = "gridColumnDetailAnnotationDateCreated";
            this.gridColumnDetailAnnotationDateCreated.FieldName = "_DateCreated";
            this.gridColumnDetailAnnotationDateCreated.Visible = true;
            //this.gridColumnDetailAnnotationDateCreated.VisibleIndex = 1;

			
            this.gridColumnDetailAnnotationDateCreated.ColumnEdit = this.riDetailAnnotationDateCreated;
            this.gridColumnDetailAnnotationDateCreated.DisplayFormat.FormatString = "G";
            this.gridColumnDetailAnnotationDateCreated.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;

			// 
            // riDetailAnnotationDateCreated
            // 
            this.riDetailAnnotationDateCreated.AutoHeight = false;
            this.riDetailAnnotationDateCreated.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.riDetailAnnotationDateCreated.CalendarTimeEditing = DevExpress.Utils.DefaultBoolean.True;
            this.riDetailAnnotationDateCreated.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.riDetailAnnotationDateCreated.FirstDayOfWeek = System.DayOfWeek.Monday;
            this.riDetailAnnotationDateCreated.Name = "riDetailAnnotationDateCreated";
			

	//lbErrCodes LB_STDCALL OnActionButton_evt_Annotation_IndexMarker(lb_I_Unknown* uk);
	

			
			this.gridIndexMarkerView.GridControl = this.gridIndexMarker;
			this.gridIndexMarkerView.Name = "gridIndexMarkerView";
			this.gridIndexMarkerView.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.gridIndexMarkerView.OptionsDetail.AllowExpandEmptyDetails = true;
            this.gridIndexMarkerView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top;
            this.gridIndexMarkerView.OptionsView.ShowAutoFilterRow = true;
            this.gridIndexMarkerView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True;
            this.gridIndexMarkerView.KeyUp += new System.Windows.Forms.KeyEventHandler(this.gridIndexMarkerView_KeyUp);

			// 
			// IndexMarkerPerFormGridView
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.gridIndexMarker);
			this.Name = "IndexMarkerPerFormGridView";
			this.Size = new System.Drawing.Size(445, 271);
			this.Load += new System.EventHandler(this.IndexMarkersView_Load);

			
            ((System.ComponentModel.ISupportInitialize)(this.riDateCreated.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.riDateCreated)).EndInit();
			






		// End Init for relation definitions


	//lbErrCodes LB_STDCALL OnActionButton_evt_BookCoordinate_IndexMarker(lb_I_Unknown* uk);
	
            ((System.ComponentModel.ISupportInitialize)(this.riDetailAnnotationDateCreated.CalendarTimeProperties)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.riDetailAnnotationDateCreated)).EndInit();
			

	//lbErrCodes LB_STDCALL OnActionButton_evt_Annotation_IndexMarker(lb_I_Unknown* uk);
	




			//((System.ComponentModel.ISupportInitialize)(this.IndexMarkerBindingSource)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.gridIndexMarker)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.gridIndexMarkerView)).EndInit();
			this.ResumeLayout(false);

		}

		#endregion

		//private System.Windows.Forms.BindingSource IndexMarkerBindingSource;
		private DevExpress.XtraGrid.GridControl gridIndexMarker;
		private DevExpress.XtraGrid.Views.Grid.GridView gridIndexMarkerView;

		// Relation definitions for detail grid and columns

	
		private DevExpress.XtraGrid.Views.Grid.GridView gridBookCoordinateView;


        private DevExpress.XtraGrid.Columns.GridColumn gridColumnDetailBookCoordinateBookName;
			
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnDetailBookCoordinatePage;
			
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnDetailBookCoordinateSubject;
			
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnDetailBookCoordinateChapter;
			
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnDetailBookCoordinateVerse;
			

	//lbErrCodes LB_STDCALL OnActionButton_evt_BookCoordinate_IndexMarker(lb_I_Unknown* uk);
	
		private DevExpress.XtraGrid.Views.Grid.GridView gridAnnotationView;


        private DevExpress.XtraGrid.Columns.GridColumn gridColumnDetailAnnotationText;
			
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnDetailAnnotationDateCreated;
			
            // Phonenumber format
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit riDetailAnnotationDateCreated;
			

	//lbErrCodes LB_STDCALL OnActionButton_evt_Annotation_IndexMarker(lb_I_Unknown* uk);
	
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnAlphanumericTag;
			
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnDateCreated;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit riDateCreated;
			
	}
}
