using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pracrica_11
{
    public partial class basepart_
    {
        public string CpuSpecs
        {
            get
            {
                if (this.parttypeid != 1) return "";
                using (var db = new Practica_11Entities())
                {
                    var cpu = db.cpu_.Find(this.id);
                    if (cpu == null) return "";
                    var socket = db.socket_.Find(cpu.socketid)?.name;
                    return $"Сокет: {socket} | Ядер: {cpu.numberofcores} | Частота: {cpu.basecorefrequency}-{cpu.maxcorefrequency} ГГц | TDP: {cpu.thermalpower} Вт";
                }
            }
        }

        public string GpuSpecs
        {
            get
            {
                if (this.parttypeid != 2) return "";
                using (var db = new Practica_11Entities())
                {
                    var gpu = db.gpu_.Find(this.id);
                    if (gpu == null) return "";
                    var iface = db.gpuinterface_.Find(gpu.gpuinterfaceid)?.name;
                    return $"Интерфейс: {iface} | Память: {gpu.videomemory} ГБ | Шина: {gpu.memorybus} бит | Реком. БП: {gpu.recommendpower} Вт";
                }
            }
        }

        public string MoboSpecs
        {
            get
            {
                if (this.parttypeid != 4) return "";
                using (var db = new Practica_11Entities())
                {
                    var mobo = db.motherboard_.Find(this.id);
                    if (mobo == null) return "";
                    var socket = db.socket_.Find(mobo.socketid)?.name;
                    var form = db.formfactor_.Find(mobo.formfactorid)?.name;
                    var mem = db.memorytype_.Find(mobo.memorytypeid)?.name;
                    return $"Сокет: {socket} | Форм-фактор: {form} | Память: {mem} | Слотов RAM: {mobo.memoryslots}";
                }
            }
        }

        public string RamSpecs
        {
            get
            {
                if (this.parttypeid != 3) return "";
                using (var db = new Practica_11Entities())
                {
                    var ram = db.ram_.Find(this.id);
                    if (ram == null) return "";
                    var mem = db.memorytype_.Find(ram.memorytypeid)?.name;
                    return $"Тип: {mem} | Объем: {ram.capacity} ГБ ({ram.count} планки) | Частота: {ram.ghz} МГц | Тайминги: {ram.timings}";
                }
            }
        }

        public string CaseSpecs
        {
            get
            {
                if (this.parttypeid != 5) return "";
                using (var db = new Practica_11Entities())
                {
                    var c = db.case_.Find(this.id);
                    if (c == null) return "";
                    var size = db.casesize_.Find(c.sizeid)?.name;
                    return $"Размер: {size} | Слотов расширения: {c.expansionslots} | Вентиляторов: {c.fans}";
                }
            }
        }

        public string PsuSpecs
        {
            get
            {
                if (this.parttypeid != 6) return "";
                using (var db = new Practica_11Entities())
                {
                    var psu = db.powersupply_.Find(this.id);
                    if (psu == null) return "";
                    var cert = db.certificate_.Find(psu.certificationid)?.name;
                    return $"Мощность: {psu.power} Вт | Сертификат: {cert}";
                }
            }
        }

        public string CoolerSpecs
        {
            get
            {
                if (this.parttypeid != 7) return "";
                using (var db = new Practica_11Entities())
                {
                    var cooler = db.processorcooler_.Find(this.id);
                    if (cooler == null) return "";
                    var fan = db.fandimension_.Find(cooler.fandimensionid)?.name;
                    return $"Вентилятор: {fan} | Тепловые трубки: {cooler.heatpipes} | Скорость: {cooler.minspeed}-{cooler.maxspeed} об/мин";
                }
            }
        }

        public string StorageSpecs
        {
            get
            {
                if (this.parttypeid != 8) return "";
                using (var db = new Practica_11Entities())
                {
                    var storage = db.storagedevice_.Find(this.id);
                    if (storage == null) return "";

                    var iface = db.storagedeviceinterface_.Find(storage.storagedeviceinterfaceid)?.name;
                    var type = db.storagedevicetype_.Find(storage.storagedevicetypeid)?.name;

                    string extra = "";
                    if (type == "SSD")
                    {
                        var ssd = db.ssd_.Find(this.id);
                        if (ssd != null) extra = $" | TBW: {ssd.tbw}";
                    }
                    else if (type == "HDD")
                    {
                        var hdd = db.hdd_.Find(this.id);
                        if (hdd != null) extra = $" | Скорость вращения: {hdd.rotationspeed} об/мин";
                    }

                    return $"Тип: {type} | Объем: {storage.capacity} ГБ | Интерфейс: {iface}{extra}";
                }
            }
        }

        public string AllSpecs
        {
            get
            {
                switch (this.parttypeid)
                {
                    case 1: return CpuSpecs;
                    case 2: return GpuSpecs;
                    case 3: return RamSpecs;
                    case 4: return MoboSpecs;
                    case 5: return CaseSpecs;
                    case 6: return PsuSpecs;
                    case 7: return CoolerSpecs;
                    case 8: return StorageSpecs;
                    default: return "";
                }
            }
        }

    }
}
