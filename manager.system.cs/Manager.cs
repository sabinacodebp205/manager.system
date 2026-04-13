using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp39
{
    public class Manager<T> where T : BaseEntitly

    {
        private List<T> items = new List<T>();

        public void Add(T entity)
        {
            foreach (var item in items)
            {
                if (item.Id == entity.Id)
                {
                    Console.WriteLine("Bu Id artıq var");
                    return;
                }
            }

            items.Add(entity); 
            Console.WriteLine("Əlavə olundu");
        }
        public void Remove(int id)
        {
            T found = null;

            foreach (var item in items)
            {
                if (item.Id == id)
                {
                    found = item;
                    break;
                }
            }

            if (found != null)
            {
                items.Remove(found);
                Console.WriteLine("Silindi");
            }
            else
            {
                Console.WriteLine("Tapılmadı");
            }
        }
        public void Update(T entity)
        {
            T found = null;

            foreach (var item in items)
            {
                if (item.Id == entity.Id)
                {
                    found = item;
                    break;
                }
            }

            if (found != null)
            {
                items.Remove(found);
                items.Add(entity);
                Console.WriteLine("Yeniləndi");
            }
            else
            {
                Console.WriteLine("Tapılmadı");
            }
        }



        public T GetById(int _id)
        {
            foreach (var item in items)
            {
                if (item.Id == _id)
                {
                    return item;
                }
            }

            Console.WriteLine("Tapılmadı");
            return null;
        }
        public void GetAll()
        {
            foreach(var item in items)
            { Console.WriteLine(item); }

        }
            
        
    }
}  