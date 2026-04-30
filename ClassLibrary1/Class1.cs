using System;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using Autodesk.Civil.DatabaseServices;

[assembly: CommandClass(typeof(ClassLibrary1.Class1))]

namespace ClassLibrary1
{
    public class Class1
    {
        [CommandMethod("EXPORT_SURFACE")]
        public void ExportSurface()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            Editor ed = doc.Editor;
            Database db = doc.Database;

            try
            {
                // выбрать поверхность
                PromptEntityOptions peo = new PromptEntityOptions("\nВыберите поверхность TIN: ");
                peo.SetRejectMessage("\nЭто не поверхность.");
                peo.AddAllowedClass(typeof(TinSurface), false);
                PromptEntityResult per = ed.GetEntity(peo);

                if (per.Status != PromptStatus.OK) return;

                using (Transaction tr = db.TransactionManager.StartTransaction())
                {
                    TinSurface surface = tr.GetObject(per.ObjectId, OpenMode.ForRead) as TinSurface;

                    if (surface == null)
                    {
                        ed.WriteMessage("\nОшибка: объект не является TIN-поверхностью.");
                        return;
                    }

                    // вывод вершин в консоль AutoCAD
                    int count = 0;
                    foreach (TinSurfaceVertex v in surface.Vertices)
                    {
                        var pt = v.Location;
                        ed.WriteMessage($"\nТочка {++count}: X={pt.X:F2}, Y={pt.Y:F2}, Z={pt.Z:F2}");
                    }

                    tr.Commit();
                }
            }
            catch (System.Exception ex)
            {
                ed.WriteMessage($"\nОшибка: {ex.Message}");
            }
        }
    }
}